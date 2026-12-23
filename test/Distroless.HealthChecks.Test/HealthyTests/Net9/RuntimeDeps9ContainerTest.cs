namespace Distroless.HealthChecks.Test.HealthyTests.Net9;

public class RuntimeDeps9ContainerTest(ITestOutputHelper output, ITestContextAccessor testContext,
    HealthCheckImageFixture healthCheck)
    : HealthyContainerTest<RuntimeDeps9Data>(output, testContext, healthCheck);

public abstract class RuntimeDeps9Data : ITestData
{
    public static TheoryData<string, string> GetTheoryData()
    {
        var images =
            Utils.GetImageTagsFromDockerfile(
                "test/Distroless.Sample.WebApp/healthyContainerTest.runtime-deps9.bases.Dockerfile");
        var data = new TheoryData<string, string>();

        string baseImageType = TestSettings.Current.BaseImageType;
        foreach (var image in Utils.FilterByBaseImageType(images, baseImageType))
        {
            data.Add(image.Image, image.Tag);
        }

        return data;
    }
}
