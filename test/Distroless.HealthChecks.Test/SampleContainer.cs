using System.Text.Json;
using Aspire.Hosting;
using Aspire.Hosting.ApplicationModel;
using Aspire.Hosting.Testing;
using Distroless.HealthChecks.Test.ParameterTests;

namespace Distroless.HealthChecks.Test;

/// <summary>
///     The sample web app on a given runtime image, with the health check copied in as its <c>HEALTHCHECK</c>.
/// </summary>
public sealed class SampleContainer : IAsyncDisposable
{
    private const string ResourceName = "distroless-sample";
    private const string Dockerfile = "test/Distroless.Sample.WebApp/Dockerfile";

    /// <summary>The <c>--retries</c> of the HEALTHCHECK in the sample Dockerfile.</summary>
    private const int Retries = 3;

    private static readonly TimeSpan HealthTimeout = TimeSpan.FromSeconds(30);

    private readonly IDistributedApplicationTestingBuilder _builder;
    private readonly string _id;
    private readonly string _image;
    private readonly ITestOutputHelper _output;

    private SampleContainer(IDistributedApplicationTestingBuilder builder, ResourceEvent resource,
        ITestOutputHelper output)
    {
        _builder = builder;
        _id = GetProperty(resource, "container.id");
        _image = GetProperty(resource, "container.image");
        _output = output;
    }

    /// <summary>Starts the container and waits until the app inside it serves requests.</summary>
    public static async Task<SampleContainer> StartAsync(DockerImage runtime, HealthCheckImageFixture healthCheck,
        IReadOnlyDictionary<string, string> environment, ITestOutputHelper output,
        CancellationToken cancellationToken)
    {
        var builder = DistributedApplicationTestingBuilder.Create();
        try
        {
            var sample = builder.AddDockerfile(ResourceName, Utils.RepositoryRoot, Dockerfile)
                .WithBuildArg("IMAGE", runtime.Image)
                .WithBuildArg("RUNTIME_TAG", runtime.Tag)
                .WithBuildArg("BASE_IMAGE_TYPE", Utils.CurrentBaseImageType())
                .WithBuildArg("HEALTHCHECK_IMAGE", healthCheck.Image)
                .WithContainerRuntimeArgs("--add-host", "alexaka1.dev:127.0.0.1")
                .WithHttpEndpoint(targetPort: 8080)
                .WithHttpHealthCheck("/healthz");
            foreach ((string name, string value) in environment)
            {
                sample.WithEnvironment(name, value);
            }

            var app = await builder.BuildAsync(cancellationToken);
            await app.StartAsync(cancellationToken);
            var ready = await app.ResourceNotifications.WaitForResourceHealthyAsync(ResourceName,
                WaitBehavior.StopOnResourceUnavailable, cancellationToken);
            return new SampleContainer(builder, ready, output);
        }
        catch
        {
            await builder.DisposeAsync();
            throw;
        }
    }

    /// <summary>Waits for Docker's verdict on the container's <c>HEALTHCHECK</c>.</summary>
    public async Task AssertHealthAsync(HealthStatus expected, CancellationToken cancellationToken)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(HealthTimeout);

        // A check can fail while the app is still starting, so only count failures from here on.
        int earlierFailures = (await GetHealthAsync(timeout.Token)).FailingStreak;
        DockerHealth health;
        while ((health = await GetHealthAsync(timeout.Token)).Status != "healthy"
               && health.FailingStreak < earlierFailures + Retries)
        {
            await Task.Delay(TimeSpan.FromMilliseconds(250), timeout.Token);
        }

        var actual = health.Status == "healthy" ? HealthStatus.Healthy : HealthStatus.UnHealthy;
        if (actual != expected)
        {
            _output.WriteLine(await Docker.RunAsync(["logs", _id], cancellationToken));
            _output.WriteLine(await Docker.RunAsync(["inspect", "--format", "{{json .State.Health}}", _id],
                cancellationToken));
        }

        Assert.Equal(expected, actual);
    }

    public async Task<byte[]> ReadFileAsync(string path, CancellationToken cancellationToken)
    {
        string file = Path.GetTempFileName();
        try
        {
            await Docker.RunAsync(["cp", $"{_id}:{path}", file], cancellationToken);
            return await File.ReadAllBytesAsync(file, cancellationToken);
        }
        finally
        {
            File.Delete(file);
        }
    }

    public async ValueTask DisposeAsync()
    {
        // Disposing the builder also disposes the app it built.
        await _builder.DisposeAsync();
        // Aspire keeps the images it builds, and every test builds its own.
        await Docker.RunAsync(["image", "rm", "--force", _image]);
    }

    private async Task<DockerHealth> GetHealthAsync(CancellationToken cancellationToken)
    {
        string json = await Docker.RunAsync(["inspect", "--format", "{{json .State.Health}}", _id], cancellationToken);
        return JsonSerializer.Deserialize<DockerHealth>(json)
               ?? throw new InvalidOperationException("The container has no health check.");
    }

    private static string GetProperty(ResourceEvent resource, string name)
    {
        return resource.Snapshot.Properties.Single(property => property.Name == name).Value?.ToString()
               ?? throw new InvalidOperationException($"The container has no {name}.");
    }

    private sealed record DockerHealth(string Status, int FailingStreak);
}
