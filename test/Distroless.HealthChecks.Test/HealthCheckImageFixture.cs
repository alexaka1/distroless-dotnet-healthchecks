using Distroless.HealthChecks.Test;

[assembly: AssemblyFixture(typeof(HealthCheckImageFixture))]

namespace Distroless.HealthChecks.Test;

/// <summary>
///     The health check image under test: <c>HEALTHCHECK_IMAGE</c> if set, otherwise built from the working tree.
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
