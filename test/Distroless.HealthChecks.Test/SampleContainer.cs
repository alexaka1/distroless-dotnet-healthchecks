using Aspire.Hosting.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Console;

namespace Distroless.HealthChecks.Test;

/// <summary>
///     The sample web app on a given runtime image, with the health check copied in as its <c>HEALTHCHECK</c>.
/// </summary>
public sealed class SampleContainer : IAsyncDisposable
{
    private const string HealthCheckName = "docker";
    private static readonly TimeSpan s_healthTimeout = TimeSpan.FromSeconds(30);

    private readonly string _name = $"distroless-sample-{Guid.NewGuid():N}";
    private readonly IDistributedApplicationTestingBuilder _builder = DistributedApplicationTestingBuilder.Create();
    private readonly ContainerResource _resource;
    private DistributedApplication? _app;

    private SampleContainer(DockerImage runtime, string healthCheckImage,
        IReadOnlyDictionary<string, string> environment, ITestOutputHelper output)
    {
        // The full log goes to the test output, and the console gets what needs attention.
        _builder.Services.AddLogging(logging => logging
            .AddXUnit(output)
            .AddFilter<ConsoleLoggerProvider>(null, LogLevel.Warning)
            // Containers are unhealthy on purpose here, and the assertions report their health.
            .AddFilter<ConsoleLoggerProvider>("Microsoft.Extensions.Diagnostics.HealthChecks", LogLevel.None)
            // Fails when a local Aspire tool connects while the app shuts down.
            .AddFilter<ConsoleLoggerProvider>("Aspire.Hosting.Backchannel", LogLevel.None));
        _builder.Services.AddHealthChecks().AddAsyncCheck(HealthCheckName, GetDockerHealthAsync);
        var sample = _builder.AddDockerfile("distroless-sample", Utils.RepositoryRoot,
                "test/Distroless.Sample.WebApp/Dockerfile")
            .WithBuildArg("IMAGE", runtime.Image)
            .WithBuildArg("RUNTIME_TAG", runtime.Tag)
            .WithBuildArg("BASE_IMAGE_TYPE", runtime.BaseImageType)
            .WithBuildArg("HEALTHCHECK_IMAGE", healthCheckImage)
            .WithContainerName(_name)
            .WithContainerRuntimeArgs("--add-host", "alexaka1.dev:127.0.0.1")
            .WithHealthCheck(HealthCheckName);
        foreach ((string name, string value) in environment)
        {
            sample.WithEnvironment(name, value);
        }

        _resource = sample.Resource;
    }

    private ResourceNotificationService Notifications => _app!.ResourceNotifications;

    public static async Task<SampleContainer> StartAsync(DockerImage runtime, HealthCheckImageFixture healthCheck,
        IReadOnlyDictionary<string, string> environment, ITestOutputHelper output,
        CancellationToken cancellationToken)
    {
        string healthCheckImage = await healthCheck.GetImageAsync(runtime.BaseImageType);
        var container = new SampleContainer(runtime, healthCheckImage, environment, output);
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
        timeout.CancelAfter(s_healthTimeout);
        try
        {
            // Healthy is final. Unhealthy is not, because the first checks can run before the app listens.
            await Notifications.WaitForResourceAsync(_resource.Name,
                resource => GetDockerReport(resource)?.Status is { } status
                            && (status == HealthStatus.Healthy || status == expected),
                timeout.Token);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            // The assertion below reports the state the container is stuck in.
        }

        Notifications.TryGetCurrentState(_resource.Name, out var current);
        var report = current is null ? null : GetDockerReport(current);
        Assert.True(report?.Status == expected,
            $"Expected {expected}, but Docker reports: {report?.Description ?? "nothing"}");
    }

    public async Task<byte[]> ReadFileAsync(string path, CancellationToken cancellationToken)
    {
        string file = Path.GetTempFileName();
        try
        {
            await Docker.RunAsync(["cp", $"{_name}:{path}", file], cancellationToken);
            return await File.ReadAllBytesAsync(file, cancellationToken);
        }
        finally
        {
            File.Delete(file);
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_app is not null)
        {
            await _app.StopAsync();
            await _app.RemoveImageAsync(_resource.GetImageName());
        }

        await _builder.DisposeAsync();
    }

    private async Task StartAsync(CancellationToken cancellationToken)
    {
        _app = await _builder.BuildAsync(cancellationToken);
        await _app.StartAsync(cancellationToken);
        var resource = await Notifications.WaitForResourceAsync(_resource.Name,
            resource => resource.Snapshot.State?.Text is { } state
                        && (state == KnownResourceStates.Running || KnownResourceStates.TerminalStates.Contains(state)),
            cancellationToken);
        Assert.Equal(KnownResourceStates.Running, resource.Snapshot.State?.Text);
    }

    private static HealthReportSnapshot? GetDockerReport(ResourceEvent resource)
    {
        // A failed call to Docker is also reported as unhealthy, but with an exception.
        return resource.Snapshot.HealthReports.SingleOrDefault(report =>
            report is { Name: HealthCheckName, ExceptionText: null });
    }

    /// <summary>Aspire has no view of a container's own <c>HEALTHCHECK</c>, so ask Docker.</summary>
    private async Task<HealthCheckResult> GetDockerHealthAsync(CancellationToken cancellationToken)
    {
        string health = await Docker.RunAsync(["inspect", "--format", "{{.State.Health.Status}} {{json .State.Health.Log}}", _name],
            cancellationToken);
        return health.Split(' ')[0] switch
        {
            "healthy" => HealthCheckResult.Healthy(health),
            "unhealthy" => HealthCheckResult.Unhealthy(health),
            _ => HealthCheckResult.Degraded(health),
        };
    }
}
