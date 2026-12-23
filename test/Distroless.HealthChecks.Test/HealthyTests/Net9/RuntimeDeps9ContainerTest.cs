namespace Distroless.HealthChecks.Test.HealthyTests.Net9;

public class RuntimeDeps9ContainerTest(ITestOutputHelper output, ITestContextAccessor testContext,
    HealthCheckImageFixture healthCheck)
    : HealthyContainerTest<RuntimeDeps9Data>(output, testContext, healthCheck);

public abstract class RuntimeDeps9Data : ITestData
{
    public static string RuntimeImages =>
        "test/Distroless.Sample.WebApp/healthyContainerTest.runtime-deps9.bases.Dockerfile";
}
