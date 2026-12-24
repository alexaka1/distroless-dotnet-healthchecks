namespace Distroless.HealthChecks.Test.HealthyTests.Net11;

public class RuntimeDeps11ContainerTest(ITestOutputHelper output, ITestContextAccessor testContext,
    PrebuiltImagesFixture images)
    : HealthyContainerTest<RuntimeDeps11Data>(output, testContext, images);

public abstract class RuntimeDeps11Data : ITestData
{
    public static string RuntimeImages =>
        "test/Distroless.Sample.WebApp/healthyContainerTest.runtime-deps11.bases.Dockerfile";
}
