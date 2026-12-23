using Microsoft.Extensions.Configuration;

namespace Distroless.HealthChecks.Test;

public sealed record TestSettings
{
    public static TestSettings Current { get; } =
        new ConfigurationBuilder().AddEnvironmentVariables().Build().Get<TestSettings>() ?? new TestSettings();

    /// <summary>The OS flavor to build and test, <c>ubuntu-chiseled</c> or <c>alpine</c>.</summary>
    [ConfigurationKeyName("BASE_IMAGE_TYPE")]
    public string BaseImageType { get; init; } = "ubuntu-chiseled";

    /// <summary>An existing health check image to test, instead of one built from the working tree.</summary>
    [ConfigurationKeyName("HEALTHCHECK_IMAGE")]
    public string? HealthCheckImage { get; init; }
}
