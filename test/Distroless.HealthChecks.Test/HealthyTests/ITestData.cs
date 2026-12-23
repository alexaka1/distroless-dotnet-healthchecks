namespace Distroless.HealthChecks.Test.HealthyTests;

public interface ITestData
{
    /// <summary>The Dockerfile that lists the runtime images to test.</summary>
    static abstract string RuntimeImages { get; }
}
