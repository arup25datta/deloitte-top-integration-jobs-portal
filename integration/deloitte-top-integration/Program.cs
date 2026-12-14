using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using deloitte_top_core_framework.Caching;
using deloitte_top_core_framework.HttpClients;
using deloitte_top_core_framework.Identity;
using deloitte_top_core_framework.Identity.Azure;
using deloitte_top_core_framework.infrastructure;
using deloitte_top_integration.BL;
using deloitte_top_integration.Infrastructure.Configuration;
using Deloitte.Core.Mapper.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;

var builder = WebApplication.CreateBuilder(args);
var assembly = Assembly.GetExecutingAssembly();
// Add services to the container.

var allowSpecificOrigins = "allowSpecificOrigins";
var allowedOrigins = CorsOriginConfiguration.GetAllowedOrigins(builder.Configuration);

// Validate CORS configuration at startup, not at request time
if (allowedOrigins.Length == 0)
{
    throw new InvalidOperationException("CORS origins are not configured. Set FormAp:url, MAT:url and ApiUrls:hourscollection.");
}

builder.Services.AddDeloitteMapper(assembly);

builder.Configuration.AddKeyVault("KeyVault");

builder.Services.AddCacheService(builder.Configuration);

AddIdentityServices(builder, builder.Services);
builder.Services.AddClients(builder.Configuration);
Microsoft.Extensions.DependencyInjection.MvcServiceCollectionExtensions.AddControllers(builder.Services);
builder.Services.AddBL();
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: allowSpecificOrigins,
                      policy =>
                      {
                          policy.WithOrigins(allowedOrigins)
                                .AllowAnyHeader()
                                .AllowAnyMethod();
                      });
});
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwagger("Integration");

builder.Services.AddCustomBadRequest();
builder.Services.AddHealthChecks();
builder.Services.AddAppInsightSetCloudRoleName(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseTOPExceptionHandler("/api");
if (app.Environment.IsDevelopment())
{
    app.UseSwaggerExtension();
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI(app.Environment);
}
app.UseCors(allowSpecificOrigins);
//app.UseHttpsRedirection();

app.UseIdentity();

app.MapControllers();
app.MapHealthChecks("/healthz", new HealthCheckOptions
{
    ResultStatusCodes =
    {
        [HealthStatus.Healthy] = StatusCodes.Status200OK,
        [HealthStatus.Degraded] = StatusCodes.Status200OK,
        [HealthStatus.Unhealthy] = StatusCodes.Status500InternalServerError
    }
}).AllowAnonymous();

app.Run();

static void AddIdentityServices(WebApplicationBuilder builder, IServiceCollection serviceCollection)
{
    AzureOptions azureADOptions = new AzureOptions();
    builder.Configuration.GetSection("AzureAd").Bind(azureADOptions);

    builder.Services.AddIdentity(azureADOptions, builder.Configuration.GetSection("AzureAd"));
}


