using System.Net;
using System.Text.Json.Nodes;
using Azure.Core;
using deloitte_top_portal.Infrastructure.Services;
using Microsoft.Extensions.Configuration;

namespace deloitte_top_portal_tests.Infrastructure.Services;

public class TelemetryRelayServiceTests
{
    private sealed class StubHttpMessageHandler : HttpMessageHandler
    {
        public HttpRequestMessage? LastRequest { get; private set; }
        public string? LastRequestBody { get; private set; }
        public HttpStatusCode ResponseStatusCode { get; set; } = HttpStatusCode.OK;

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            LastRequest = request;
            LastRequestBody = request.Content is null ? null : await request.Content.ReadAsStringAsync(cancellationToken);
            return new HttpResponseMessage(ResponseStatusCode);
        }
    }

    private static IConfiguration BuildConfiguration(string? connectionString, bool useManagedIdentity = false) =>
        new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ApplicationInsights:ConnectionString"] = connectionString,
                ["ApplicationInsights:UseManagedIdentity"] = useManagedIdentity.ToString().ToLower()
            })
            .Build();

    private static TelemetryRelayService BuildService(StubHttpMessageHandler handler, string? connectionString, bool useManagedIdentity = false, TokenCredential? credential = null)
    {
        var httpClient = new HttpClient(handler);
        var factory = Substitute.For<IHttpClientFactory>();
        factory.CreateClient("AppInsightsRelay").Returns(httpClient);
        return new TelemetryRelayService(
            factory,
            BuildConfiguration(connectionString, useManagedIdentity),
            Substitute.For<ILogger<TelemetryRelayService>>(),
            credential
        );
    }

    [Fact]
    public async Task ForwardAsync_WithNoConnectionStringConfigured_ReturnsFalseAndDoesNotCallHttpClient()
    {
        // Arrange
        var handler = new StubHttpMessageHandler();
        var service = BuildService(handler, null);

        // Act
        var result = await service.ForwardAsync("[{\"iKey\":\"attacker-supplied\"}]", CancellationToken.None);

        // Assert
        result.Should().BeFalse();
        handler.LastRequest.Should().BeNull();
    }

    [Fact]
    public async Task ForwardAsync_ReplacesClientSuppliedInstrumentationKeyWithServerSideKey()
    {
        // Arrange
        var handler = new StubHttpMessageHandler();
        var connectionString = "InstrumentationKey=real-server-key;IngestionEndpoint=https://region.in.applicationinsights.azure.com/";
        var service = BuildService(handler, connectionString);

        var payload = "[{\"iKey\":\"attacker-supplied\",\"name\":\"Event\"}]";

        // Act
        var result = await service.ForwardAsync(payload, CancellationToken.None);

        // Assert
        result.Should().BeTrue();
        handler.LastRequest!.RequestUri.Should().Be(new Uri("https://region.in.applicationinsights.azure.com/v2.1/track"));
        var forwarded = JsonNode.Parse(handler.LastRequestBody!)!.AsArray();
        forwarded[0]!["iKey"]!.ToString().Should().Be("real-server-key");
    }

    [Fact]
    public async Task ForwardAsync_WithInvalidJson_ReturnsFalseAndDoesNotCallHttpClient()
    {
        // Arrange
        var handler = new StubHttpMessageHandler();
        var connectionString = "InstrumentationKey=real-server-key;IngestionEndpoint=https://region.in.applicationinsights.azure.com/";
        var service = BuildService(handler, connectionString);

        // Act
        var result = await service.ForwardAsync("not-json", CancellationToken.None);

        // Assert
        result.Should().BeFalse();
        handler.LastRequest.Should().BeNull();
    }

    [Fact]
    public async Task ForwardAsync_WhenIngestionReturnsFailureStatus_ReturnsFalse()
    {
        // Arrange
        var handler = new StubHttpMessageHandler { ResponseStatusCode = HttpStatusCode.ServiceUnavailable };
        var connectionString = "InstrumentationKey=real-server-key;IngestionEndpoint=https://region.in.applicationinsights.azure.com/";
        var service = BuildService(handler, connectionString);

        // Act
        var result = await service.ForwardAsync("{\"iKey\":\"attacker-supplied\"}", CancellationToken.None);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public async Task ForwardAsync_WhenUseManagedIdentityTrue_AddsAuthorizationHeader()
    {
        // Arrange
        var handler = new StubHttpMessageHandler();
        var connectionString = "InstrumentationKey=real-server-key;IngestionEndpoint=https://region.in.applicationinsights.azure.com/";

        var credential = Substitute.For<TokenCredential>();
        credential.GetTokenAsync(Arg.Any<TokenRequestContext>(), Arg.Any<CancellationToken>())
            .Returns(new ValueTask<AccessToken>(new AccessToken("test-bearer-token", DateTimeOffset.UtcNow.AddHours(1))));

        var service = BuildService(handler, connectionString, useManagedIdentity: true, credential: credential);

        // Act
        var result = await service.ForwardAsync("[{\"iKey\":\"x\"}]", CancellationToken.None);

        // Assert
        result.Should().BeTrue();
        handler.LastRequest!.Headers.Authorization!.Scheme.Should().Be("Bearer");
        handler.LastRequest.Headers.Authorization.Parameter.Should().Be("test-bearer-token");
    }

    [Fact]
    public async Task ForwardAsync_WhenUseManagedIdentityTrueAndTokenAcquisitionFails_ReturnsFalseWithoutCallingIngestion()
    {
        // Arrange
        var handler = new StubHttpMessageHandler();
        var connectionString = "InstrumentationKey=real-server-key;IngestionEndpoint=https://region.in.applicationinsights.azure.com/";

        var credential = Substitute.For<TokenCredential>();
        credential.GetTokenAsync(Arg.Any<TokenRequestContext>(), Arg.Any<CancellationToken>())
            .Returns(new ValueTask<AccessToken>(Task.FromException<AccessToken>(new Exception("MSI unavailable"))));

        var service = BuildService(handler, connectionString, useManagedIdentity: true, credential: credential);

        // Act
        var result = await service.ForwardAsync("[{\"iKey\":\"x\"}]", CancellationToken.None);

        // Assert
        result.Should().BeFalse();
        handler.LastRequest.Should().BeNull();
    }
}
