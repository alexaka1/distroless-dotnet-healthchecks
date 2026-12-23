using System.Text.Json;
using Aspire.Hosting;
using Aspire.Hosting.ApplicationModel;
using Aspire.Hosting.Testing;
using Distroless.HealthChecks.Test.ParameterTests;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Distroless.HealthChecks.Test;

/// <summary>
///     The sample web app on a given runtime image, with the health check copied in as its <c>HEALTHCHECK</c>.
/// </summary>
public sealed class SampleContainer : IAsyncDisposable
{
    private const string Dockerfile = "test/Distroless.Sample.WebApp/Dockerfile";

    /// <summary>The <c>--retries</c> of the HEALTHCHECK in the sample Dockerfile.</summary>
    private const int Retries = 3;

    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(30);

    private readonly IDistributedApplicationTestingBuilder _builder = DistributedApplicationTestingBuilder.Create();
    private readonly ITestOutputHelper _output;
    private readonly ContainerResource _resource;
    private string _id = "";

    private SampleContainer(DockerImage runtime, HealthCheckImageFixture healthCheck,
        IReadOnlyDictionary<string, string> environment, ITestOutputHelper output)
    {
        _output = output;
        _builder.Services.AddLogging(logging => logging.ClearProviders().AddXUnit(output));
        var sample = _builder.AddDockerfile("distroless-sample", Utils.RepositoryRoot, Dockerfile)
            .WithBuildArg("IMAGE", runtime.Image)
            .WithBuildArg("RUNTIME_TAG", runtime.Tag)
            .WithBuildArg("BASE_IMAGE_TYPE", Utils.CurrentBaseImageType())
            .WithBuildArg("HEALTHCHECK_IMAGE", healthCheck.Image)
            .WithContainerRuntimeArgs("--add-host", "alexaka1.dev:127.0.0.1");
        foreach ((string name, string value) in environment)
        {
            sample.WithEnvironment(name, value);
        }

        _resource = sample.Resource;
    }

    /// <summary>Starts the container and waits until the app inside it has started.</summary>
    public static async Task<SampleContainer> StartAsync(DockerImage runtime, HealthCheckImageFixture healthCheck,
        IReadOnlyDictionary<string, string> environment, ITestOutputHelper output,
        CancellationToken cancellationToken)
    {
        var container = new SampleContainer(runtime, healthCheck, environment, output);
        try
        {
            await container.StartAsync(cancellationToken);
            return container;
        }
        catch
        {
            await container.DisposeAsync();
            throw;
        }
    }

    /// <summary>Waits for Docker's verdict on the container's <c>HEALTHCHECK</c>.</summary>
    public async Task AssertHealthAsync(HealthStatus expected, CancellationToken cancellationToken)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(Timeout);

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
        // Aspire leaves the images it builds behind.
        if (_resource.TryGetContainerImageName(out string? image))
        {
            await Docker.RunAsync(["image", "rm", "--force", image]);
        }
    }

    private async Task StartAsync(CancellationToken cancellationToken)
    {
        var app = await _builder.BuildAsync(cancellationToken);
        await app.StartAsync(cancellationToken);
        var running = await app.ResourceNotifications.WaitForResourceHealthyAsync(_resource.Name,
            WaitBehavior.StopOnResourceUnavailable, cancellationToken);
        _id = running.Snapshot.Properties.Single(property => property.Name == "container.id").Value?.ToString()
              ?? throw new InvalidOperationException("The container has no ID.");

        // Read the log, because the container's ports are out of reach when the tests run in the devcontainer.
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(Timeout);
        var logs = app.Services.GetRequiredService<ResourceLoggerService>().WatchAsync(_resource);
        await foreach (var lines in logs.WithCancellation(timeout.Token))
        {
            if (lines.Any(line => line.Content.Contains("Application started.", StringComparison.Ordinal)))
            {
                return;
            }
        }

        throw new InvalidOperationException("The sample app stopped before it had started.");
    }

    private async Task<DockerHealth> GetHealthAsync(CancellationToken cancellationToken)
    {
        string json = await Docker.RunAsync(["inspect", "--format", "{{json .State.Health}}", _id], cancellationToken);
        return JsonSerializer.Deserialize<DockerHealth>(json)
               ?? throw new InvalidOperationException("The container has no health check.");
    }

    private sealed record DockerHealth(string Status, int FailingStreak);
}
