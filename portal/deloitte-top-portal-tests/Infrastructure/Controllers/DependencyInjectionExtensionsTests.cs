using deloitte_top_portal.Infrastructure.Controllers;
using Microsoft.Extensions.DependencyInjection;

namespace deloitte_top_portal_tests.Infrastructure.Controllers;

public class DependencyInjectionExtensionsTests
{
    [Fact]
    public void AddAPIGatewayControllers_WhenCalled_AddsControllers()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        var result = services.AddAPIGatewayControllers();

        // Assert
        result.Should().NotBeNull();
        result.Should().BeSameAs(services);
        services.Should().Contain( x =>x.ServiceType!=null &&  (x.ServiceType.Name.Contains("Controller") ||
                                      x.ServiceType.FullName.Contains("Mvc")));
    }

    [Fact]
    public void AddAPIGatewayControllers_WhenCalled_ReturnsServiceCollection()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        var result = services.AddAPIGatewayControllers();

        // Assert
        result.Should().BeOfType<ServiceCollection>();
    }

    [Fact]
    public void AddAPIGatewayControllers_WhenCalledMultipleTimes_DoesNotThrow()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        var act = () =>
        {
            services.AddAPIGatewayControllers();
            services.AddAPIGatewayControllers();
        };

        // Assert
        act.Should().NotThrow();
    }

    [Fact]
    public void AddAPIGatewayControllers_WhenServiceCollectionIsEmpty_AddsServices()
    {
        // Arrange
        var services = new ServiceCollection();
        var initialCount = services.Count;

        // Act
        services.AddAPIGatewayControllers();

        // Assert
        services.Count.Should().BeGreaterThan(initialCount);
    }
}
