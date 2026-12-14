using System.Net.Http.Headers;
using System.Text;
using System.Text.Json.Nodes;
using Azure.Core;
using deloitte_top_core_framework.abstraction.Azure;
using deloitte_top_portal.Infrastructure.Interface;

namespace deloitte_top_portal.Infrastructure.Services;

// The real Instrumentation Key never leaves this service - it is read from server-side configuration
// (Key Vault-backed ApplicationInsights:ConnectionString) and stamped onto each envelope before forwarding.
public class TelemetryRelayService : ITelemetryRelayService
{
    private const string DefaultIngestionEndpoint = "https://dc.services.visualstudio.com/";
    private static readonly string[] MonitorScopes = ["https://monitor.azure.com/.default"];

    private readonly HttpClient _httpClient;
    private readonly ILogger<TelemetryRelayService> _logger;
    private readonly TokenCredential _credential;
    private readonly bool _useManagedIdentity;
    private readonly string? _instrumentationKey;
    private readonly string _ingestionEndpoint;

    public TelemetryRelayService(IHttpClientFactory httpClientFactory, IConfiguration configuration, ILogger<TelemetryRelayService> logger, TokenCredential? credential = null)
    {
        ArgumentNullException.ThrowIfNull(httpClientFactory);
        ArgumentNullException.ThrowIfNull(configuration);

        _httpClient = httpClientFactory.CreateClient("AppInsightsRelay");
        _logger = logger;
        _useManagedIdentity = configuration.GetValue<bool>("ApplicationInsights:UseManagedIdentity");
        _credential = credential ?? AzureCredentialFactory.Create(configuration["ApplicationInsights:ManagedIdentityClientId"]);

        var connectionString = configuration["ApplicationInsights:ConnectionString"];
        (_instrumentationKey, _ingestionEndpoint) = ParseConnectionString(connectionString);
    }

    public async Task<bool> ForwardAsync(string telemetryPayload, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(_instrumentationKey))
        {
            _logger.LogWarning("Application Insights connection string is not configured; telemetry payload was discarded");
            return false;
        }

        JsonNode? envelopes;
        try
        {
            envelopes = JsonNode.Parse(telemetryPayload);
        }
        catch (System.Text.Json.JsonException ex)
        {
            _logger.LogWarning(ex, "Discarded telemetry payload that was not valid JSON");
            return false;
        }

        StampInstrumentationKey(envelopes);

        using var request = new HttpRequestMessage(HttpMethod.Post, new Uri(new Uri(_ingestionEndpoint), "v2.1/track"));

        if (_useManagedIdentity)
        {
            try
            {
                var token = await _credential.GetTokenAsync(new TokenRequestContext(MonitorScopes), cancellationToken);
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token.Token);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Could not acquire Azure credential for App Insights; telemetry discarded: {Message}", ex.Message);
                return false;
            }
        }

        request.Content = new StringContent(envelopes!.ToJsonString(), Encoding.UTF8, "application/json");

        var response = await _httpClient.SendAsync(request, cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);
            _logger.LogWarning("Application Insights ingestion rejected relayed telemetry with status {StatusCode}: {ResponseBody}", (int)response.StatusCode, responseBody);
        }

        return response.IsSuccessStatusCode;
    }

    private void StampInstrumentationKey(JsonNode? envelopes)
    {
        if (envelopes is JsonArray array)
        {
            foreach (var envelope in array)
            {
                StampInstrumentationKey(envelope);
            }
            return;
        }

        if (envelopes is JsonObject envelopeObject)
        {
            envelopeObject["iKey"] = _instrumentationKey;
        }
    }

    private static (string? InstrumentationKey, string IngestionEndpoint) ParseConnectionString(string? connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            return (null, DefaultIngestionEndpoint);
        }

        string? instrumentationKey = null;
        var ingestionEndpoint = DefaultIngestionEndpoint;

        foreach (var part in connectionString.Split(';', StringSplitOptions.RemoveEmptyEntries))
        {
            var pair = part.Split('=', 2);
            if (pair.Length != 2)
            {
                continue;
            }

            switch (pair[0].Trim().ToUpperInvariant())
            {
                case "INSTRUMENTATIONKEY":
                    instrumentationKey = pair[1].Trim();
                    break;
                case "INGESTIONENDPOINT":
                    ingestionEndpoint = pair[1].Trim().TrimEnd('/') + "/";
                    break;
            }
        }

        return (instrumentationKey, ingestionEndpoint);
    }
}
