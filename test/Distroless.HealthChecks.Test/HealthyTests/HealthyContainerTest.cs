using DotNet.Testcontainers.Containers;
using JetBrains.Annotations;

namespace Distroless.HealthChecks.Test.HealthyTests;

[UsedImplicitly(ImplicitUseTargetFlags.WithInheritors)]
public abstract class HealthyContainerTest<TData>(ITestOutputHelper output, ITestContextAccessor testContext,
    HealthCheckImageFixture healthCheck) where TData : ITestData
{
    public static IEnumerable<TheoryDataRow<string, string>> Data =>
        Utils.GetImageTagsFromDockerfile(TData.RuntimeImages).Select(image => image.ToTheoryDataRow());

    [Theory]
    [MemberData(nameof(Data))]
    [UsedImplicitly]
    public async Task Container_is_healthy(string image, string runtimeTag)
    {
        await using var container = await SampleContainer.StartAsync(new DockerImage(image, runtimeTag), healthCheck,
            new Dictionary<string, string> { ["DISTROLESS_HEALTHCHECKS_Uri"] = "http://localhost:8080/healthz" },
            output, testContext.Current.CancellationToken);

        await container.AssertHealthAsync(TestcontainersHealthStatus.Healthy, testContext.Current.CancellationToken);
    }
}
