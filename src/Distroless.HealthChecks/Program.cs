using Distroless.HealthChecks;
using Distroless.HealthChecks.Checks;
using Distroless.HealthChecks.Features;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

const string EnvironmentPrefix = "DISTROLESS_HEALTHCHECKS_";

IHost host;
try
{
    Utils.SetCurrentDirectoryToBinaryLocation();
    var settings = new HostApplicationBuilderSettings
    {
        Args = args,
        Configuration = new ConfigurationManager(),
        ContentRootPath = Directory.GetCurrentDirectory(),
    };
    settings.Configuration.AddInMemoryCollection([
        new KeyValuePair<string, string?>("Logging:LogLevel:Default", "Error"),
    ]);
    settings.Configuration.AddEnvironmentVariables(EnvironmentPrefix);
    var builder = Host.CreateApplicationBuilder(settings);
    var config = builder.Configuration;
    // The host puts appsettings.json and the unprefixed environment variables, which the app in the container
    // also uses, above the settings it was given. Ours are more specific, and the arguments still come last.
    config.AddEnvironmentVariables(EnvironmentPrefix).AddCommandLine(args);
    builder.Services
        .AddSingleton<IValidateOptions<HealthCheckOptions>, HealthCheckOptionsValidator>()
        .AddOptions<HealthCheckOptions>()
        .Bind(config)
        .ValidateOnStart();
    builder.Services.AddOptions<Features>()
        .Bind(config.GetSection(Features.Key))
        .ValidateOnStart();

    builder.Logging.ClearProviders();

    builder.Services.AddSingleton<SimpleHealthCheck>();
    builder.Services.AddSingleton<IPostConfigureOptions<HealthCheckOptions>, PostConfigureHealthCheckOptions>();
    builder.Services.AddSingleton<StatusResult>();

    builder.Services.AddHostedService<HealthCheckHostedService>();
    host = builder.Build();
}
catch (Exception e)
{
    Console.Error.WriteLine("Healthcheck failed to start");
    Console.Error.WriteLine(e);
    return StatusResult.ExitCodes.UnHealthy;
}

var result = host.Services.GetRequiredService<StatusResult>();
try
{
    host.Run();
}
catch (Exception e)
{
    ConsoleLog.Critical("Program", "Healthcheck terminated unexpectedly", e);
    return StatusResult.ExitCodes.UnHealthy;
}

return StatusResult.ToExitCode(result.HealthStatus);
