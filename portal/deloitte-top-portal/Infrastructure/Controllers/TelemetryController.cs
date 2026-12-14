using deloitte_top_portal.Infrastructure.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.RateLimiting;

namespace deloitte_top_portal.Infrastructure.Controllers;

// Browser-facing relay for Application Insights telemetry - see PEN test finding:
// "Unauthenticated Write Access to Application Telemetry Pipeline via Insights Instrumentation Key".
// The real Instrumentation Key/connection string is never sent to the browser; this endpoint is the
// only party that talks to Azure ingestion, protected by CORS (PortalWeb policy), rate limiting and a payload size cap.
[ApiController]
[AllowAnonymous]
[Route("v1/[controller]")]
public class TelemetryController : ControllerBase
{
    private const long MaxPayloadBytes = 64 * 1024;
    private const string RateLimiterPolicyName = "telemetry";
    private const string RelayFailedMessage = "Telemetry relay failed to forward the browser payload to Application Insights";

    private readonly ITelemetryRelayService _telemetryRelayService;
    private readonly ILogger<TelemetryController> _logger;

    public TelemetryController(ITelemetryRelayService telemetryRelayService, ILogger<TelemetryController> logger)
    {
        _telemetryRelayService = telemetryRelayService;
        _logger = logger;
    }

    [HttpPost("track")]
    [EnableRateLimiting(RateLimiterPolicyName)]
    [RequestSizeLimit(MaxPayloadBytes)]
    public async Task<IActionResult> Track(CancellationToken cancellationToken)
    {
        using var reader = new StreamReader(Request.Body);
        var payload = await reader.ReadToEndAsync(cancellationToken);

        if (string.IsNullOrWhiteSpace(payload))
        {
            return BadRequest();
        }

        var forwarded = await _telemetryRelayService.ForwardAsync(payload, cancellationToken);
        if (!forwarded)
        {
            _logger.LogWarning(RelayFailedMessage);
        }

        // Always accept so client-side telemetry failures never surface as user-facing errors.
        return Accepted();
    }
}
