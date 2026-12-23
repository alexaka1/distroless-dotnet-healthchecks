namespace Distroless.HealthChecks.Test.HealthyTests.Net11;

public class RuntimeDeps11ContainerTest(ITestOutputHelper output, ITestContextAccessor testContext,
    HealthCheckImageFixture healthCheck)
    : HealthyContainerTest<RuntimeDeps11Data>(output, testContext, healthCheck);

public abstract class RuntimeDeps11Data : ITestData
{
    public static TheoryData<string, string> GetTheoryData()
    {
        var images =
            Utils.GetImageTagsFromDockerfile(
                "test/Distroless.Sample.WebApp/healthyContainerTest.runtime-deps11.bases.Dockerfile");
        var data = new TheoryData<string, string>();

        string baseImageType = TestSettings.Current.BaseImageType;
        foreach (var image in Utils.FilterByBaseImageType(images, baseImageType))
        {
            data.Add(image.Image, image.Tag);
        }

        return data;
    }
}
