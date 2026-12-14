using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace TopAzureFunctions.Functions;

public class FunctionHealthzHttp
{
    private readonly HealthCheckService _healthCheckService;

    public FunctionHealthzHttp(HealthCheckService healthCheckService)
    {
        _healthCheckService = healthCheckService;
    }

    [Function("Healthz")]
    public async Task<IActionResult> Run([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "healthz")] HttpRequest req)
    {
        var healthReport = await _healthCheckService.CheckHealthAsync();
        return new OkObjectResult(Enum.GetName(typeof(HealthStatus), healthReport.Status));
    }
}
