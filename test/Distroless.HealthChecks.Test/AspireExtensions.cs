using Aspire.Hosting;
using Aspire.Hosting.ApplicationModel;
using Aspire.Hosting.Publishing;
using Microsoft.Extensions.DependencyInjection;

namespace Distroless.HealthChecks.Test;

public static class AspireExtensions
{
    public static string GetImageName(this ContainerResource resource)
    {
        return resource.TryGetContainerImageName(out string? image)
            ? image
            : throw new InvalidOperationException($"{resource.Name} has no image.");
    }

    /// <summary>Removes an image Aspire built, if the build got that far.</summary>
    public static async Task RemoveImageAsync(this DistributedApplication app, string image)
    {
        var runtime = await app.Services.GetRequiredService<IContainerRuntimeResolver>().ResolveAsync();
        var inspection = await runtime.InspectImageConfigAsync(image, CancellationToken.None);
        if (inspection.Status == ContainerImageInspectionStatus.Succeeded)
        {
            await runtime.RemoveImageAsync(image, CancellationToken.None);
        }
    }
}
