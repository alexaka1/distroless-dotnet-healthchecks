namespace Distroless.HealthChecks.Test.HealthyTests.Net8;

public class RuntimeDeps8ContainerTest(ITestOutputHelper output, ITestContextAccessor testContext,
    PrebuiltImagesFixture images)
    : HealthyContainerTest<RuntimeDeps8Data>(output, testContext, images);

public abstract class RuntimeDeps8Data : ITestData
{
    public static string RuntimeImages =>
        "test/Distroless.Sample.WebApp/healthyContainerTest.runtime-deps8.bases.Dockerfile";
}
