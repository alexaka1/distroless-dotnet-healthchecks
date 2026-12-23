using System.Collections.Concurrent;
using Aspire.Hosting.Publishing;
using Aspire.Hosting.Testing;
using Distroless.HealthChecks.Test;
using Microsoft.Extensions.DependencyInjection;

[assembly: AssemblyFixture(typeof(HealthCheckImageFixture))]

namespace Distroless.HealthChecks.Test;

/// <summary>
///     The health check images under test, one per base image type. Each is built when the first test asks for it.
/// </summary>
public sealed class HealthCheckImageFixture : IAsyncLifetime
{
    private readonly IDistributedApplicationTestingBuilder _builder = DistributedApplicationTestingBuilder.Create();
    private readonly Dictionary<string, ContainerResource> _resources = [];
    private readonly ConcurrentDictionary<string, Lazy<Task<string>>> _images = [];
    private readonly ConcurrentBag<string> _builtImages = [];
    private CancellationToken _cancellationToken;
    private DistributedApplication? _app;

    public async ValueTask InitializeAsync()
    {
        _cancellationToken = TestContext.Current.CancellationToken;
        foreach (string baseImageType in (string[])[BaseImageTypes.UbuntuChiseled, BaseImageTypes.Alpine])
        {
            _resources[baseImageType] = _builder.AddDockerfile($"distroless-dotnet-healthchecks-{baseImageType}",
                    Utils.RepositoryRoot, "src/Distroless.HealthChecks/Dockerfile", stage: "binary")
                .WithBuildArg("BASE_IMAGE_TYPE", baseImageType)
                .Resource;
        }

        _app = await _builder.BuildAsync(_cancellationToken);
    }

    public Task<string> GetImageAsync(string baseImageType)
    {
        return _images.GetOrAdd(baseImageType, type => new Lazy<Task<string>>(() => BuildAsync(type))).Value;
    }

    public async ValueTask DisposeAsync()
    {
        foreach (string image in _builtImages)
        {
            await _app!.RemoveImageAsync(image);
        }

        await _builder.DisposeAsync();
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

        var resource = _resources[baseImageType];
        await _app!.Services.GetRequiredService<IResourceContainerImageManager>()
            .BuildImageAsync(resource, _cancellationToken);
        string image = resource.GetImageName();
        _builtImages.Add(image);
        return image;
    }
}
