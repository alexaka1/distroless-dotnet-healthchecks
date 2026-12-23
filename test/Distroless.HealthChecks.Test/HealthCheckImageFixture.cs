using System.Collections.Concurrent;
using Distroless.HealthChecks.Test;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Images;

[assembly: AssemblyFixture(typeof(HealthCheckImageFixture))]

namespace Distroless.HealthChecks.Test;

/// <summary>
///     The health check images under test, one per base image type. Each is built when the first test asks for it.
/// </summary>
public sealed class HealthCheckImageFixture : IAsyncLifetime
{
    private readonly ConcurrentDictionary<string, Lazy<Task<string>>> _images = [];
    private readonly ConcurrentBag<IFutureDockerImage> _builtImages = [];
    private CancellationToken _cancellationToken;

    public ValueTask InitializeAsync()
    {
        _cancellationToken = TestContext.Current.CancellationToken;
        return ValueTask.CompletedTask;
    }

    public Task<string> GetImageAsync(string baseImageType)
    {
        return _images.GetOrAdd(baseImageType, type => new Lazy<Task<string>>(() => BuildAsync(type))).Value;
    }

    public async ValueTask DisposeAsync()
    {
        foreach (var image in _builtImages)
        {
            await image.DisposeAsync();
        }
    }

    private async Task<string> BuildAsync(string baseImageType)
    {
        string? existing = baseImageType == BaseImageTypes.Alpine
            ? TestSettings.Current.AlpineImage
            : TestSettings.Current.UbuntuImage;
        if (!string.IsNullOrEmpty(existing))
        {
            return existing;
        }

        var dockerCli = Utils.GetImageTagsFromDockerfile("test/Distroless.HealthChecks.Test/docker-cli.Dockerfile")
            .Single();
        var image = new BuildKitImageFromDockerfileBuilder($"{dockerCli.Image}:{dockerCli.Tag}")
            .WithContextDirectory(Utils.RepositoryRoot)
            .WithDockerfileDirectory(Path.Combine(Utils.RepositoryRoot, "src/Distroless.HealthChecks"))
            .WithDockerfile("Dockerfile")
            .WithTarget("binary")
            .WithBuildArgument("BASE_IMAGE_TYPE", baseImageType)
            .Build();
        _builtImages.Add(image);
        await image.CreateAsync(_cancellationToken);
        return image.FullName;
    }
}
