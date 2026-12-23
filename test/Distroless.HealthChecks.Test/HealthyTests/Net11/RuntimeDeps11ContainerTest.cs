namespace Distroless.HealthChecks.Test.HealthyTests.Net11;

public class RuntimeDeps11ContainerTest(ITestOutputHelper output, ITestContextAccessor testContext,
    HealthCheckImageFixture healthCheck)
    : HealthyContainerTest<RuntimeDeps11Data>(output, testContext, healthCheck);

public abstract class RuntimeDeps11Data : ITestData
{
    public static string RuntimeImages =>
        "test/Distroless.Sample.WebApp/healthyContainerTest.runtime-deps11.bases.Dockerfile";
}
