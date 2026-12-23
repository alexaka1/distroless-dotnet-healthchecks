using JetBrains.Annotations;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Distroless.HealthChecks.Test.ParameterTests;

public sealed class UrlsTest(ITestOutputHelper output, ITestContextAccessor testContext,
    HealthCheckImageFixture healthCheck)
{
    private const string Tags = "test/Distroless.Sample.WebApp/urlsTest.bases.Dockerfile";

    public static TheoryData<string, string, string[], HealthStatus> Data
    {
        get
        {
            (string[] urls, HealthStatus expected)[] urls =
            [
                ([GetUrl(HealthStatus.Healthy)], HealthStatus.Healthy),
                ([GetUrl(HealthStatus.Healthy), "http://localhost:8080/healthz", GetUrl(HealthStatus.Healthy)],
                    HealthStatus.Healthy),
                ([GetUrl(HealthStatus.Unhealthy)], HealthStatus.Unhealthy),
                ([GetUrl(HealthStatus.Healthy), GetUrl(HealthStatus.Healthy), GetUrl(HealthStatus.Unhealthy)],
                    HealthStatus.Unhealthy),
                ([GetUrl(HealthStatus.Degraded)], HealthStatus.Unhealthy),
                (["http://127.0.0.1:8080/healthz"], HealthStatus.Healthy),
                (["http://alexaka1.dev:8080/healthz"], HealthStatus.Healthy),
                (["https://status.cloud.google.com/"], HealthStatus.Unhealthy),
            ];
            var data = new TheoryData<string, string, string[], HealthStatus>();
            foreach (var image in Utils.FilterByBaseImageType(Utils.GetImageTagsFromDockerfile(Tags),
                         TestSettings.Current.BaseImageType))
            {
                foreach (var url in urls)
                {
                    data.Add(image.Image, image.Tag, url.urls, url.expected);
                }
            }

            return data;
        }
    }

    [Theory]
    [MemberData(nameof(Data))]
    [UsedImplicitly]
    public async Task Container_returns_expected_health_status(string image, string runtimeTag, string[] urls,
        HealthStatus expected)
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

    private static string GetUrl(HealthStatus desired)
    {
        return desired switch
        {
            HealthStatus.Healthy => "http://localhost:8080/healthz",
            HealthStatus.Unhealthy => "http://localhost:8080/healthz/1",
            HealthStatus.Degraded => "http://localhost:8080/healthz/2",
            _ => throw new ArgumentOutOfRangeException(nameof(desired), desired, null),
        };
    }
}
