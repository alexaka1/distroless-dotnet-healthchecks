namespace Distroless.HealthChecks.Test.HealthyTests.Net9;

public class RuntimeDeps9ContainerTest(ITestOutputHelper output, ITestContextAccessor testContext,
    PrebuiltImagesFixture images)
    : HealthyContainerTest<RuntimeDeps9Data>(output, testContext, images);

public abstract class RuntimeDeps9Data : ITestData
{
    public static string RuntimeImages =>
        "test/Distroless.Sample.WebApp/healthyContainerTest.runtime-deps9.bases.Dockerfile";
}
