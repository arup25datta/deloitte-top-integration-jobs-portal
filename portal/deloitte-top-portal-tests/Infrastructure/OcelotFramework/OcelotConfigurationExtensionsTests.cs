using deloitte_top_portal.Infrastructure.OcelotFramework;
using Microsoft.Extensions.Configuration;

namespace deloitte_top_portal_tests.Infrastructure.OcelotFramework;

public class OcelotConfigurationExtensionsTests
{
    [Fact]
    public void GetOcelotConfiguration_WhenConfigurationIsNull_ThrowsArgumentNullException()
    {
        // Arrange
        IConfiguration? configuration = null;

        // Act
        var act = () => configuration.GetOcelotConfiguration();

        // Assert
        act.Should().Throw<ArgumentNullException>()
            .WithParameterName("configuration");
    }

    [Fact]
    public void GetOcelotConfiguration_WhenValidConfiguration_ReturnsConfigurationRoot()
    {
        // Arrange
        var ocelotConfig = new Dictionary<string, string?>
        {
            { "Ocelot:Routes:led:UpstreamPathTemplate", "/led/{everything}" },
            { "Ocelot:GlobalRouteConfiguration:DownstreamPathTemplate", "/{everything}" },
            { "Ocelot:GlobalRouteConfiguration:DownstreamScheme", "https" },
            { "ApiUrls:led", "https://localhost:5002" }
        };

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(ocelotConfig)
            .Build();

        // Act
        var result = configuration.GetOcelotConfiguration();

        // Assert
        result.Should().NotBeNull();
        result.Should().BeAssignableTo<IConfigurationRoot>();
    }

    [Fact]
    public void GetOcelotConfiguration_WhenMultipleRoutes_ReturnsAllRoutes()
    {
        // Arrange
        var ocelotConfig = new Dictionary<string, string?>
        {
            { "Ocelot:Routes:led:UpstreamPathTemplate", "/led/{everything}" },
            { "Ocelot:Routes:hc:UpstreamPathTemplate", "/hc/{everything}" },
            { "Ocelot:Routes:hub:UpstreamPathTemplate", "/hub/{everything}" },
            { "Ocelot:GlobalRouteConfiguration:DownstreamPathTemplate", "/{everything}" },
            { "Ocelot:GlobalRouteConfiguration:DownstreamScheme", "https" },
            { "ApiUrls:led", "https://localhost:5002" },
            { "ApiUrls:hc", "https://localhost:5003" },
            { "ApiUrls:hub", "https://localhost:5004" }
        };

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(ocelotConfig)
            .Build();

        // Act
        var result = configuration.GetOcelotConfiguration();

        // Assert
        result.Should().NotBeNull();

        // Check that all three routes exist (order may vary)
        var allValues = result.AsEnumerable().Select(x => x.Value).ToList();
        allValues.Should().Contain("/led/{everything}");
        allValues.Should().Contain("/hc/{everything}");
        allValues.Should().Contain("/hub/{everything}");
    }

    [Fact]
    public void GetOcelotConfiguration_WhenApiUrlsConfigured_SetsDownstreamHostAndPorts()
    {
        // Arrange
        var ocelotConfig = new Dictionary<string, string?>
        {
            { "Ocelot:Routes:led:UpstreamPathTemplate", "/led/{everything}" },
            { "Ocelot:GlobalRouteConfiguration:DownstreamPathTemplate", "/{everything}" },
            { "Ocelot:GlobalRouteConfiguration:DownstreamScheme", "https" },
            { "ApiUrls:led", "https://test-server.com:8080" }
        };

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(ocelotConfig)
            .Build();

        // Act
        var result = configuration.GetOcelotConfiguration();

        // Assert
        result["Routes:0:DownstreamHostAndPorts:0:Host"].Should().Be("test-server.com");
        result["Routes:0:DownstreamHostAndPorts:0:Port"].Should().Be("8080");
    }

    [Fact]
    public void GetOcelotConfiguration_WhenApiUrlWithoutPort_UsesDefaultPort443()
    {
        // Arrange
        var ocelotConfig = new Dictionary<string, string?>
        {
            { "Ocelot:Routes:led:UpstreamPathTemplate", "/led/{everything}" },
            { "Ocelot:GlobalRouteConfiguration:DownstreamPathTemplate", "/{everything}" },
            { "Ocelot:GlobalRouteConfiguration:DownstreamScheme", "https" },
            { "ApiUrls:led", "https://test-server.com" }
        };

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(ocelotConfig)
            .Build();

        // Act
        var result = configuration.GetOcelotConfiguration();

        // Assert
        result["Routes:0:DownstreamHostAndPorts:0:Port"].Should().Be("443");
    }

    [Fact]
    public void GetOcelotConfiguration_WhenDownstreamPathTemplate_AddsApiPrefix()
    {
        // Arrange
        var ocelotConfig = new Dictionary<string, string?>
        {
            { "Ocelot:Routes:led:UpstreamPathTemplate", "/led/{everything}" },
            { "Ocelot:GlobalRouteConfiguration:DownstreamPathTemplate", "/{everything}" },
            { "Ocelot:GlobalRouteConfiguration:DownstreamScheme", "https" },
            { "ApiUrls:led", "https://localhost:5002" }
        };

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(ocelotConfig)
            .Build();

        // Act
        var result = configuration.GetOcelotConfiguration();

        // Assert
        result["Routes:0:DownstreamPathTemplate"].Should().Be("/api/{everything}");
    }

    [Fact]
    public void GetOcelotConfiguration_WhenGlobalRouteConfiguration_MergesWithRoutes()
    {
        // Arrange
        var ocelotConfig = new Dictionary<string, string?>
        {
            { "Ocelot:Routes:led:UpstreamPathTemplate", "/led/{everything}" },
            { "Ocelot:GlobalRouteConfiguration:DownstreamPathTemplate", "/{everything}" },
            { "Ocelot:GlobalRouteConfiguration:DownstreamScheme", "https" },
            { "Ocelot:GlobalRouteConfiguration:AuthenticationOptions:AuthenticationProviderKey", "Bearer" },
            { "ApiUrls:led", "https://localhost:5002" }
        };

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(ocelotConfig)
            .Build();

        // Act
        var result = configuration.GetOcelotConfiguration();

        // Assert
        result["Routes:0:AuthenticationOptions:AuthenticationProviderKey"].Should().Be("Bearer");
    }

    [Fact]
    public void GetOcelotConfiguration_WhenEmptyRoutes_ReturnsEmptyConfiguration()
    {
        // Arrange
        var ocelotConfig = new Dictionary<string, string?>
        {
            { "Ocelot:GlobalRouteConfiguration:DownstreamPathTemplate", "/{everything}" }
        };

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(ocelotConfig)
            .Build();

        // Act
        var result = configuration.GetOcelotConfiguration();

        // Assert
        result.Should().NotBeNull();
    }

    [Fact]
    public void GetOcelotConfiguration_WhenInvalidApiUrl_UsesUrlAsHost()
    {
        // Arrange
        var ocelotConfig = new Dictionary<string, string?>
        {
            { "Ocelot:Routes:led:UpstreamPathTemplate", "/led/{everything}" },
            { "Ocelot:GlobalRouteConfiguration:DownstreamPathTemplate", "/{everything}" },
            { "ApiUrls:led", "invalid-url" }
        };

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(ocelotConfig)
            .Build();

        // Act
        var result = configuration.GetOcelotConfiguration();

        // Assert
        result["Routes:0:DownstreamHostAndPorts:0:Host"].Should().Be("invalid-url");
        result["Routes:0:DownstreamHostAndPorts:0:Port"].Should().Be("443");
    }
}
