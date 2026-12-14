global using Microsoft.AspNetCore.Mvc;
global using deloitte_top_core_framework.Identity;
global using deloitte_top_core_framework.Identity.Azure;
using deloitte_top_core_framework.Caching;
using deloitte_top_core_framework.infrastructure;
using deloitte_top_portal.Infrastructure.Services;
using deloitte_top_portal.Infrastructure.OcelotFramework;
using Ocelot.DependencyInjection;
using Ocelot.Middleware;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using PoralAPI = deloitte_top_portal.Infrastructure.Controllers.DependencyInjectionExtensions;
using deloitte_top_portal.Infrastructure.Interface;
using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.RateLimiting;


var builder = WebApplication.CreateBuilder(args);

builder.Configuration
        .AddKeyVault("KeyVault")
        .AddJsonFile("ocelot.json", optional: false, reloadOnChange: true);

AddIdentityServices(builder);

string[] AllowedOrigins = builder.Configuration.GetSection("AllowedOrigins")?.Get<string[]>() ?? throw new ApplicationException("AllowedOrigins key is not configured");

builder.Services.AddCors(
    options =>
    {
        options.AddPolicy("PortalWeb", policy => { policy.WithOrigins(AllowedOrigins).AllowAnyHeader().AllowAnyMethod(); });
    });

builder.Services.AddOcelot(builder.Configuration.GetOcelotConfiguration());

PoralAPI.AddAPIGatewayControllers(builder.Services);

builder.Services
            .AddCacheService(builder.Configuration)
            .AddSingleton<IAuthorizationService, AuthorizationService>()
            .AddSingleton<ILoggedOutSessions, LoggedOutSessions>()
            .AddTOPException(builder.Configuration)
            .AddAppInsightSetCloudRoleName(builder.Configuration)
            .AddHealthChecks();

builder.Services.AddHttpClient("AppInsightsRelay");
builder.Services.AddSingleton<ITelemetryRelayService, TelemetryRelayService>();

const int TelemetryRateLimitPerWindow = 60;

builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("telemetry", limiterOptions =>
    {
        limiterOptions.PermitLimit = TelemetryRateLimitPerWindow;
        limiterOptions.Window = TimeSpan.FromSeconds(10);
        limiterOptions.QueueLimit = 0;
    });
});

var app = builder.Build();

app.UseCors("PortalWeb");
app.UseIdentity();
app.UseRateLimiter();
app.UseRateLimitClientIdHeader();

app.MapWhen(PathStartsWithUpstreamRoute, _ => _.UseOcelot(OcelotPipelines.UsePreAuthorizationMiddleware()).Wait());

app.MapHealthChecks("/healthz", new HealthCheckOptions
{
    ResultStatusCodes =
    {
        [HealthStatus.Healthy] = StatusCodes.Status200OK,
        [HealthStatus.Degraded] = StatusCodes.Status200OK,
        [HealthStatus.Unhealthy] = StatusCodes.Status500InternalServerError
    }
});
app.MapControllers();

app.Run();

[ExcludeFromCodeCoverage]
static void AddIdentityServices(WebApplicationBuilder builder)
{
    AzureOptions azureADOptions = new AzureOptions();
    builder.Configuration.GetSection("AzureAd").Bind(azureADOptions);
    builder.Services.AddIdentity(azureADOptions);
}

[ExcludeFromCodeCoverage]
static bool PathStartsWithUpstreamRoute(HttpContext context) => PathStartsWith(context.Request.Path.Value ?? "/");

[ExcludeFromCodeCoverage]
static bool PathStartsWith(string path)
        => path.StartsWith("/led", StringComparison.OrdinalIgnoreCase)
            || path.StartsWith("/hc", StringComparison.OrdinalIgnoreCase)
            || path.StartsWith("/hub", StringComparison.OrdinalIgnoreCase);

// Make Program class accessible to test project
[ExcludeFromCodeCoverage]
public partial class Program { }

