namespace Distroless.HealthChecks.Test;

public record DockerImage(string Image, string Tag)
{
    /// <summary>The <c>BASE_IMAGE_TYPE</c> that matches this image's libc.</summary>
    public string BaseImageType => Tag.Contains("alpine", StringComparison.OrdinalIgnoreCase)
        ? BaseImageTypes.Alpine
        : BaseImageTypes.UbuntuChiseled;

    /// <summary>The major .NET version of the runtime, which CI uses to split the tests.</summary>
    public string RuntimeVersion => Tag.Split('.')[0];

    public TheoryDataRow<string, string> ToTheoryDataRow()
    {
        return new TheoryDataRow<string, string>(Image, Tag).WithTrait(nameof(BaseImageType), BaseImageType)
            .WithTrait(nameof(RuntimeVersion), RuntimeVersion);
    }
}
