using Aspire.Hosting;
using Aspire.Hosting.ApplicationModel;
using Aspire.Hosting.Publishing;
using Aspire.Hosting.Testing;
using Distroless.HealthChecks.Test;
using Microsoft.Extensions.DependencyInjection;

[assembly: AssemblyFixture(typeof(HealthCheckImageFixture))]

namespace Distroless.HealthChecks.Test;

/// <summary>
///     The health check image under test: <c>HEALTHCHECK_IMAGE</c> if set, otherwise built from the working tree.
/// </summary>
public sealed class HealthCheckImageFixture : IAsyncLifetime
{
    private readonly IDistributedApplicationTestingBuilder _builder = DistributedApplicationTestingBuilder.Create();
    private DistributedApplication? _app;

    public string Image { get; private set; } = "";

    public async ValueTask InitializeAsync()
    {
        if (Environment.GetEnvironmentVariable("HEALTHCHECK_IMAGE") is { Length: > 0 } image)
        {
            Image = image;
            return;
        }

        var cancellationToken = TestContext.Current.CancellationToken;
        var healthCheck = _builder.AddDockerfile("distroless-dotnet-healthchecks", Utils.RepositoryRoot,
                "src/Distroless.HealthChecks/Dockerfile", stage: "binary")
            .WithBuildArg("BASE_IMAGE_TYPE", Utils.CurrentBaseImageType());
        _app = await _builder.BuildAsync(cancellationToken);
        await _app.Services.GetRequiredService<IResourceContainerImageManager>()
            .BuildImageAsync(healthCheck.Resource, cancellationToken);
        Image = healthCheck.Resource.GetImageName();
    }

    public async ValueTask DisposeAsync()
    {
        if (_app is not null)
        {
            await _app.RemoveImageAsync(Image);
        }

        await _builder.DisposeAsync();
    }
}
