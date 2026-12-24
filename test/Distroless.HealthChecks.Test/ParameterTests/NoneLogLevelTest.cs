using DotNet.Testcontainers.Containers;
using JetBrains.Annotations;

namespace Distroless.HealthChecks.Test.ParameterTests;

public sealed class NoneLogLevelTest(ITestOutputHelper output, ITestContextAccessor testContext,
    HealthCheckImageFixture healthCheck)
{
    private const string RuntimeBases =
        "test/Distroless.Sample.WebApp/healthyContainerTest.runtime-deps10.bases.Dockerfile";

    public static IEnumerable<TheoryDataRow<string, string>> Data =>
        Utils.GetImageTagsFromDockerfile(RuntimeBases)
            .DistinctBy(image => image.BaseImageType)
            .Select(image => image.ToTheoryDataRow());

    [Theory]
    [MemberData(nameof(Data))]
    [UsedImplicitly]
    public async Task Container_stays_unhealthy_when_default_log_level_is_none(string image, string runtimeTag)
    {
        await using var container = await SampleContainer.StartAsync(new DockerImage(image, runtimeTag), healthCheck,
            new Dictionary<string, string>
            {
                ["DISTROLESS_HEALTHCHECKS_Logging__LogLevel__Default"] = "None",
                // The sample app's log level, which the health check can see too.
                ["Logging__LogLevel__Default"] = "Information",
                ["DISTROLESS_HEALTHCHECKS_Uris__0"] = "http://localhost:8080/healthz/1",
            },
            output, testContext.Current.CancellationToken);

        await container.AssertHealthAsync(TestcontainersHealthStatus.Unhealthy, testContext.Current.CancellationToken);
        var check = await container.RunHealthCheckAsync(testContext.Current.CancellationToken);
        Assert.Equal(1, check.ExitCode);
        Assert.Empty(check.Stdout + check.Stderr);
    }
}
