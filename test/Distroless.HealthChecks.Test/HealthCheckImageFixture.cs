using Distroless.HealthChecks.Test;

[assembly: AssemblyFixture(typeof(HealthCheckImageFixture))]

namespace Distroless.HealthChecks.Test;

/// <summary>
///     Builds the health check image once per test run. Set <c>HEALTHCHECK_IMAGE</c> to test an existing image instead.
/// </summary>
public sealed class HealthCheckImageFixture : IAsyncLifetime
{
    private const string Dockerfile = "src/Distroless.HealthChecks/Dockerfile";

    public string Image { get; private set; } = "";

    public async ValueTask InitializeAsync()
    {
        if (Environment.GetEnvironmentVariable("HEALTHCHECK_IMAGE") is { Length: > 0 } image)
        {
            Image = image;
            return;
        }

        string baseImageType = Utils.CurrentBaseImageType();
        Image = $"distroless-dotnet-healthchecks:test-{baseImageType}";
        await Docker.RunAsync(
            [
                "build", "--file", Path.Combine(Utils.RepositoryRoot, Dockerfile), "--target", "binary",
                "--build-arg", $"BASE_IMAGE_TYPE={baseImageType}", "--tag", Image, Utils.RepositoryRoot,
            ],
            TestContext.Current.CancellationToken);
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;
}
