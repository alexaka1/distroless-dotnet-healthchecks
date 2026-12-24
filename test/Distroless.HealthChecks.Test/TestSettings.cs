using Microsoft.Extensions.Configuration;

namespace Distroless.HealthChecks.Test;

/// <summary>Existing images to test with. The ones left out are built from the working tree.</summary>
public sealed record TestSettings
{
    public static TestSettings Current { get; } =
        new ConfigurationBuilder().AddEnvironmentVariables().Build().Get<TestSettings>() ?? new TestSettings();

    [ConfigurationKeyName("HEALTHCHECK_IMAGE_UBUNTU")]
    public string? UbuntuImage { get; init; }

    [ConfigurationKeyName("HEALTHCHECK_IMAGE_ALPINE")]
    public string? AlpineImage { get; init; }

    [ConfigurationKeyName("SAMPLE_IMAGE_UBUNTU")]
    public string? UbuntuSampleImage { get; init; }

    [ConfigurationKeyName("SAMPLE_IMAGE_ALPINE")]
    public string? AlpineSampleImage { get; init; }
}
