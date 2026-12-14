using deloitte_top_core_framework.HttpClients;
using deloitte_top_core_framework.infrastructure;
using MediatR;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Reflection;
using TopAzureFunctions.BL;

var host = new HostBuilder()
    .ConfigureFunctionsWorkerDefaults()
    .ConfigureAppConfiguration((context, config) =>
    {
        config
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                .AddJsonFile($"appsettings.{context.HostingEnvironment.EnvironmentName}.json", optional: true, reloadOnChange: true)
                .AddKeyVault("KeyVault")
                .AddEnvironmentVariables()
                .Build();
    })
    .ConfigureServices((context, services) =>
    {
        services
                .AddLogging()
                .AddHttpContextAccessor()
                .AddClients(context.Configuration)
                .AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()))
                .AddServices()
                .AddAppInsightSetCloudRoleNameFunctionApp(context.Configuration)
                .AddHealthChecks();
    });

host.Build().Run();


