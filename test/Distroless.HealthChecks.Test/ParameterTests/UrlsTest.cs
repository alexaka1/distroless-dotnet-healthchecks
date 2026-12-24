using DotNet.Testcontainers.Containers;
using JetBrains.Annotations;

namespace Distroless.HealthChecks.Test.ParameterTests;

public sealed class UrlsTest(ITestOutputHelper output, ITestContextAccessor testContext,
    PrebuiltImagesFixture images)
{
    private const string Tags = "test/Distroless.Sample.WebApp/urlsTest.bases.Dockerfile";
    private const string HealthyUrl = "http://localhost:8080/healthz";
    private const string UnhealthyUrl = "http://localhost:8080/healthz/1";
    // Reserved for documentation (RFC 5737), so no host answers there and it needs no DNS.
    private const string ExternalUrl = "http://192.0.2.1/";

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
                (["http://127.0.0.1:8080/healthz"], TestcontainersHealthStatus.Healthy),
                (["http://alexaka1.dev:8080/healthz"], TestcontainersHealthStatus.Healthy),
            ];
            return
                from image in Utils.GetImageTagsFromDockerfile(Tags)
                from url in urls
                select new TheoryDataRow<string, string, string[], TestcontainersHealthStatus>(image.Image, image.Tag, url.urls,
                    url.expected).WithTrait(nameof(DockerImage.BaseImageType), image.BaseImageType)
                    .WithTrait(nameof(DockerImage.RuntimeVersion), image.RuntimeVersion);
        }
    }

    public static IEnumerable<TheoryDataRow<string, string>> Images =>
        Utils.GetImageTagsFromDockerfile(Tags).Select(image => image.ToTheoryDataRow());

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

        await using var container = await SampleContainer.StartAsync(new DockerImage(image, runtimeTag), images,
            environment, output, testContext.Current.CancellationToken);

        await container.AssertHealthAsync(expected, testContext.Current.CancellationToken);
    }

    [Theory]
    [MemberData(nameof(Images))]
    [UsedImplicitly]
    public async Task Container_rejects_an_external_url(string image, string runtimeTag)
    {
        await using var container = await SampleContainer.StartAsync(new DockerImage(image, runtimeTag), images,
            new Dictionary<string, string> { ["DISTROLESS_HEALTHCHECKS_Uris__0"] = ExternalUrl },
            output, testContext.Current.CancellationToken);

        await container.AssertHealthAsync(TestcontainersHealthStatus.Unhealthy, testContext.Current.CancellationToken);
        var check = await container.RunHealthCheckAsync(testContext.Current.CancellationToken);
        Assert.Contains($"{ExternalUrl} must be a loopback address", check.Stderr);
    }
}
