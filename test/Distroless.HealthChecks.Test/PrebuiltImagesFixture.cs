using System.Collections.Concurrent;
using Distroless.HealthChecks.Test;
using DotNet.Testcontainers.Builders;

[assembly: AssemblyFixture(typeof(PrebuiltImagesFixture))]

namespace Distroless.HealthChecks.Test;

/// <summary>
///     The health check under test and the sample app, each as one image per base image type.
///     Each is built when the first test asks for it.
/// </summary>
public sealed class PrebuiltImagesFixture
{
    private readonly ConcurrentDictionary<(string Dockerfile, string BaseImageType), Lazy<Task<string>>> _images = [];

    public Task<string> GetHealthCheckAsync(string baseImageType, CancellationToken cancellationToken)
    {
        return GetAsync("src/Distroless.HealthChecks/Dockerfile", baseImageType,
            baseImageType == BaseImageTypes.Alpine
                ? TestSettings.Current.AlpineImage
                : TestSettings.Current.UbuntuImage, cancellationToken);
    }

    public Task<string> GetSampleAsync(string baseImageType, CancellationToken cancellationToken)
    {
        return GetAsync("test/Distroless.Sample.WebApp/Dockerfile", baseImageType,
            baseImageType == BaseImageTypes.Alpine
                ? TestSettings.Current.AlpineSampleImage
                : TestSettings.Current.UbuntuSampleImage, cancellationToken);
    }

    private Task<string> GetAsync(string dockerfile, string baseImageType, string? existing,
        CancellationToken cancellationToken)
    {
        return string.IsNullOrEmpty(existing)
            ? _images.GetOrAdd((dockerfile, baseImageType),
                key => new Lazy<Task<string>>(() => BuildAsync(key.Dockerfile, key.BaseImageType, cancellationToken))).Value
            : Task.FromResult(existing);
    }

    private static async Task<string> BuildAsync(string dockerfile, string baseImageType,
        CancellationToken cancellationToken)
    {
        var dockerCli = Utils.GetImageTagsFromDockerfile("test/Distroless.HealthChecks.Test/docker-cli.Dockerfile")
            .Single();
        var image = new BuildKitImageFromDockerfileBuilder($"{dockerCli.Image}:{dockerCli.Tag}")
            .WithDockerfileDirectory(Utils.RepositoryRoot)
            .WithDockerfile(dockerfile)
            .WithTarget("binary")
            .WithBuildArgument("BASE_IMAGE_TYPE", baseImageType)
            .Build();
        await image.CreateAsync(cancellationToken);
        return image.FullName;
    }
}
