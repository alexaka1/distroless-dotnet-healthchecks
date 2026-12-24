namespace Distroless.HealthChecks.Test.HealthyTests.Net10;

public class RuntimeDeps10ContainerTest(ITestOutputHelper output, ITestContextAccessor testContext,
    HealthCheckImageFixture healthCheck)
    : HealthyContainerTest<RuntimeDeps10Data>(output, testContext, healthCheck);

public abstract class RuntimeDeps10Data : ITestData
{
    public static string RuntimeImages =>
        "test/Distroless.Sample.WebApp/healthyContainerTest.runtime-deps10.bases.Dockerfile";
}
