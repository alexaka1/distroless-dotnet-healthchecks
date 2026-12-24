using DotNet.Testcontainers.Containers;
using JetBrains.Annotations;

namespace Distroless.HealthChecks.Test.ParameterTests;

public sealed class UrlsTest(ITestOutputHelper output, ITestContextAccessor testContext,
    HealthCheckImageFixture healthCheck)
{
    private const string Tags = "test/Distroless.Sample.WebApp/urlsTest.bases.Dockerfile";
    private const string HealthyUrl = "http://localhost:8080/healthz";
    private const string UnhealthyUrl = "http://localhost:8080/healthz/1";
    private const string DegradedUrl = "http://localhost:8080/healthz/2";

    public static IEnumerable<TheoryDataRow<string, string, string[], TestcontainersHealthStatus>> Data
    {
        get
        {
            (string[] urls, TestcontainersHealthStatus expected)[] urls =
            [
                ([HealthyUrl], TestcontainersHealthStatus.Healthy),
                ([HealthyUrl, HealthyUrl, HealthyUrl],
                    TestcontainersHealthStatus.Healthy),
                ([UnhealthyUrl], TestcontainersHealthStatus.Unhealthy),
                ([HealthyUrl, HealthyUrl, UnhealthyUrl],
                    TestcontainersHealthStatus.Unhealthy),
                ([DegradedUrl], TestcontainersHealthStatus.Unhealthy),
                (["http://127.0.0.1:8080/healthz"], TestcontainersHealthStatus.Healthy),
                (["http://alexaka1.dev:8080/healthz"], TestcontainersHealthStatus.Healthy),
                (["https://status.cloud.google.com/"], TestcontainersHealthStatus.Unhealthy),
            ];
            return
                from image in Utils.GetImageTagsFromDockerfile(Tags)
                from url in urls
                select new TheoryDataRow<string, string, string[], TestcontainersHealthStatus>(image.Image, image.Tag, url.urls,
                    url.expected).WithTrait(nameof(DockerImage.BaseImageType), image.BaseImageType);
        }
    }

    [Theory]
    [MemberData(nameof(Data))]
    [UsedImplicitly]
    public async Task Container_returns_expected_health_status(string image, string runtimeTag, string[] urls,
        TestcontainersHealthStatus expected)
    {
        var environment = new Dictionary<string, string>
        {
            ["DISTROLESS_HEALTHCHECKS_Logging__LogLevel__Distroless.HealthChecks"] = "Trace",
        };
        foreach ((int index, string url) in urls.Index())
        {
            environment[$"DISTROLESS_HEALTHCHECKS_Uris__{index}"] = url;
        }

        await using var container = await SampleContainer.StartAsync(new DockerImage(image, runtimeTag), healthCheck,
            environment, output, testContext.Current.CancellationToken);

        await container.AssertHealthAsync(expected, testContext.Current.CancellationToken);
    }
}
