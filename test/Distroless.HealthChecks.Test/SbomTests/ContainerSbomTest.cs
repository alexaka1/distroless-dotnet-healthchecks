using System.Text;
using System.Text.Json.Nodes;

namespace Distroless.HealthChecks.Test.SbomTests;

/// <summary>
///     Checks what a consumer's SBOM scanner finds after the documented <c>COPY --from=... / /healthchecks</c>.
/// </summary>
public sealed class ContainerSbomTest(ITestOutputHelper output, ITestContextAccessor testContext,
    HealthCheckImageFixture healthCheck)
{
    private const string Tags = "test/Distroless.Sample.WebApp/urlsTest.bases.Dockerfile";
    private const string PackageName = "Alexaka1.Distroless.HealthChecks";

    [Fact]
    public async Task Copied_image_root_identifies_the_tool_and_its_runtime_pack()
    {
        var cancellationToken = testContext.Current.CancellationToken;
        var runtime = Utils.FilterByBaseImageType(Utils.GetImageTagsFromDockerfile(Tags), TestSettings.Current.BaseImageType)
            .First(image => image.Tag.StartsWith("11.0", StringComparison.Ordinal));
        await using var container = await SampleContainer.StartAsync(runtime, healthCheck,
            new Dictionary<string, string>(), output, cancellationToken);

        var bom = JsonNode.Parse(
            await container.ReadFileAsync("/healthchecks/Distroless.HealthChecks.cdx.json", cancellationToken))!;

        var root = bom["metadata"]!["component"]!;
        Assert.Equal(PackageName, root["name"]!.GetValue<string>());
        string version = root["version"]!.GetValue<string>();
        Assert.Equal($"pkg:generic/{PackageName}@{version}", root["purl"]!.GetValue<string>());
        Assert.Contains(bom["components"]!.AsArray(), component =>
            component!["purl"]!.GetValue<string>().StartsWith("pkg:nuget/Microsoft.NETCore.App.Runtime.", StringComparison.Ordinal));

        // Syft reads this note from the executable alone, so it is all a binary-only copy keeps.
        byte[] executable = await container.ReadFileAsync("/healthchecks/Distroless.HealthChecks", cancellationToken);
        byte[] note = Encoding.UTF8.GetBytes($$"""{"type":"generic","name":"{{PackageName}}","version":"{{version}}",""");
        Assert.True(executable.AsSpan().IndexOf(note) >= 0, "The executable has no ELF package note for this version.");
    }
}
