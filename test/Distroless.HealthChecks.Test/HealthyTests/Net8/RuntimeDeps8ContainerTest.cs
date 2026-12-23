namespace Distroless.HealthChecks.Test.HealthyTests.Net8;

public class RuntimeDeps8ContainerTest(ITestOutputHelper output, ITestContextAccessor testContext,
    HealthCheckImageFixture healthCheck)
    : HealthyContainerTest<RuntimeDeps8Data>(output, testContext, healthCheck);

public abstract class RuntimeDeps8Data : ITestData
{
    public static TheoryData<string, string> GetTheoryData()
    {
        var images =
            Utils.GetImageTagsFromDockerfile(
                "test/Distroless.Sample.WebApp/healthyContainerTest.runtime-deps8.bases.Dockerfile");
        var data = new TheoryData<string, string>();

        string baseImageType = TestSettings.Current.BaseImageType;
        foreach (var image in Utils.FilterByBaseImageType(images, baseImageType))
        {
            data.Add(image.Image, image.Tag);
        }

        return data;
    }
}
