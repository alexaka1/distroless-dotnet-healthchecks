using System.Text.RegularExpressions;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Configurations;
using DotNet.Testcontainers.Containers;
using DotNet.Testcontainers.Images;

namespace Distroless.HealthChecks.Test;

/// <summary>
///     The sample web app on a given runtime image, with the health check copied in as its <c>HEALTHCHECK</c>.
/// </summary>
public sealed class SampleContainer : IAsyncDisposable
{
    private readonly IFutureDockerImage _image;
    private readonly IContainer _container;
    private readonly ITestOutputHelper _output;

    private SampleContainer(DockerImage runtime, string healthCheckImage, string sampleImage,
        IReadOnlyDictionary<string, string> environment, ITestOutputHelper output)
    {
        _output = output;
        var logger = output.ToLogger<SampleContainer>();
        _image = new ImageFromDockerfileBuilder()
            // Not the repository root: the test run writes logs there, and a file that grows while it is packed fails the build.
            .WithDockerfileDirectory(Path.Combine(Utils.RepositoryRoot, "test/Distroless.Sample.WebApp"))
            .WithDockerfile("container.Dockerfile")
            .WithBuildArgument("IMAGE", runtime.Image)
            .WithBuildArgument("RUNTIME_TAG", runtime.Tag)
            .WithBuildArgument("HEALTHCHECK_IMAGE", healthCheckImage)
            .WithBuildArgument("SAMPLE_IMAGE", sampleImage)
            .WithLogger(logger)
            .Build();
        _container = new ContainerBuilder(_image)
            .WithEnvironment(environment)
            .WithExtraHost("alexaka1.dev", "127.0.0.1")
            .WithWaitStrategy(Wait.ForUnixContainer()
                .UntilMessageIsLogged(Regex.Escape("Application started."), WithTimeout)
                .AddCustomWaitStrategy(new UntilHealthCheckVerdict(), WithTimeout))
            .WithLogger(logger)
            .Build();
    }

    /// <summary>Starts the container and waits for Docker's verdict on its <c>HEALTHCHECK</c>.</summary>
    public static async Task<SampleContainer> StartAsync(DockerImage runtime, PrebuiltImagesFixture images,
        IReadOnlyDictionary<string, string> environment, ITestOutputHelper output,
        CancellationToken cancellationToken)
    {
        string healthCheckImage = await images.GetHealthCheckAsync(runtime.BaseImageType, cancellationToken);
        string sampleImage = await images.GetSampleAsync(runtime.BaseImageType, cancellationToken);
        var container = new SampleContainer(runtime, healthCheckImage, sampleImage, environment, output);
        try
        {
            await container._image.CreateAsync(cancellationToken);
            await container._container.StartAsync(cancellationToken);
            return container;
        }
        catch
        {
            await container.WriteLogsAsync();
            await container.DisposeAsync();
            throw;
        }
    }

    public async Task AssertHealthAsync(TestcontainersHealthStatus expected, CancellationToken cancellationToken)
    {
        if (_container.Health != expected)
        {
            await WriteLogsAsync();
            var check = await RunHealthCheckAsync(cancellationToken);
            _output.WriteLine($"The health check exits with {check.ExitCode}: {check.Stdout}{check.Stderr}");
        }

        Assert.Equal(expected, _container.Health);
    }

    public Task<ExecResult> RunHealthCheckAsync(CancellationToken cancellationToken)
    {
        return _container.ExecAsync(["/healthchecks/Distroless.HealthChecks"], cancellationToken);
    }

    public Task<byte[]> ReadFileAsync(string path, CancellationToken cancellationToken)
    {
        return _container.ReadFileAsync(path, cancellationToken);
    }

    public async ValueTask DisposeAsync()
    {
        await _container.DisposeAsync();
        await _image.DisposeAsync();
    }

    private async Task WriteLogsAsync()
    {
        if (_container.State != TestcontainersStates.Undefined)
        {
            (string stdout, string stderr) = await _container.GetLogsAsync();
            _output.WriteLine(stdout + stderr);
        }
    }

    private static void WithTimeout(IWaitStrategy strategy)
    {
        strategy.WithTimeout(TimeSpan.FromSeconds(30));
    }

    private sealed class UntilHealthCheckVerdict : IWaitUntil
    {
        /// <summary>The <c>--retries</c> of the HEALTHCHECK in the sample Dockerfile.</summary>
        private const int Retries = 3;

        private long? _earlierFailures;

        public Task<bool> UntilAsync(IContainer container)
        {
            // A check can fail while the app is still starting, so only count failures from here on.
            _earlierFailures ??= container.HealthCheckFailingStreak;
            return Task.FromResult(container.Health == TestcontainersHealthStatus.Healthy
                                   || container.HealthCheckFailingStreak >= _earlierFailures + Retries);
        }
    }
}
