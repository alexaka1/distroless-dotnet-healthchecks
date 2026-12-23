using JetBrains.Annotations;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Distroless.HealthChecks.Test.ParameterTests;

public sealed class NoneLogLevelTest(ITestOutputHelper output, ITestContextAccessor testContext,
    HealthCheckImageFixture healthCheck)
{
    private const string RuntimeBases =
        "test/Distroless.Sample.WebApp/healthyContainerTest.runtime-deps10.bases.Dockerfile";

    [Fact]
    [UsedImplicitly]
    public async Task Container_stays_unhealthy_when_default_log_level_is_none()
    {
        var runtime = Utils.FilterByBaseImageType(Utils.GetImageTagsFromDockerfile(RuntimeBases),
            TestSettings.Current.BaseImageType).First();

        await using var container = await SampleContainer.StartAsync(runtime, healthCheck,
            new Dictionary<string, string>
            {
                ["DISTROLESS_HEALTHCHECKS_Logging__LogLevel__Default"] = "None",
                ["DISTROLESS_HEALTHCHECKS_Uris__0"] = "http://localhost:8080/healthz/1",
            },
            output, testContext.Current.CancellationToken);

        await container.AssertHealthAsync(HealthStatus.Unhealthy, testContext.Current.CancellationToken);
    }
}
