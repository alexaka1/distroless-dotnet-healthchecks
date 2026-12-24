namespace Distroless.HealthChecks.Test.HealthyTests.Net10;

public class RuntimeDeps10ContainerTest(ITestOutputHelper output, ITestContextAccessor testContext,
    PrebuiltImagesFixture images)
    : HealthyContainerTest<RuntimeDeps10Data>(output, testContext, images);

public abstract class RuntimeDeps10Data : ITestData
{
    public static string RuntimeImages =>
        "test/Distroless.Sample.WebApp/healthyContainerTest.runtime-deps10.bases.Dockerfile";
}
