namespace deloitte_top_portal.Infrastructure.Interface;

// Forwards browser-originated telemetry to Azure Application Insights ingestion using the server-held connection string.
public interface ITelemetryRelayService
{
    Task<bool> ForwardAsync(string telemetryPayload, CancellationToken cancellationToken);
}
