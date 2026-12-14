using deloitte_top_portal.Infrastructure.Controllers;
using deloitte_top_portal.Infrastructure.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace deloitte_top_portal_tests.Infrastructure.Controllers;

public class TelemetryControllerTests
{
    private readonly ITelemetryRelayService _telemetryRelayService;
    private readonly ILogger<TelemetryController> _logger;
    private readonly TelemetryController _controller;

    public TelemetryControllerTests()
    {
        _telemetryRelayService = Substitute.For<ITelemetryRelayService>();
        _logger = Substitute.For<ILogger<TelemetryController>>();
        _controller = new TelemetryController(_telemetryRelayService, _logger);
    }

    private void SetRequestBody(string body)
    {
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Body = new MemoryStream(Encoding.UTF8.GetBytes(body));
        _controller.ControllerContext = new ControllerContext { HttpContext = httpContext };
    }

    [Fact]
    public async Task Track_WithValidPayload_ForwardsToRelayServiceAndReturnsAccepted()
    {
        // Arrange
        const string payload = "[{\"iKey\":\"attacker-supplied\",\"name\":\"Event\"}]";
        SetRequestBody(payload);
        _telemetryRelayService.ForwardAsync(payload, Arg.Any<CancellationToken>()).Returns(true);

        // Act
        var result = await _controller.Track(CancellationToken.None);

        // Assert
        result.Should().BeOfType<AcceptedResult>();
        await _telemetryRelayService.Received(1).ForwardAsync(payload, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Track_WithEmptyPayload_ReturnsBadRequestAndDoesNotForward()
    {
        // Arrange
        SetRequestBody(string.Empty);

        // Act
        var result = await _controller.Track(CancellationToken.None);

        // Assert
        result.Should().BeOfType<BadRequestResult>();
        await _telemetryRelayService.DidNotReceive().ForwardAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Track_WhenRelayServiceFailsToForward_StillReturnsAccepted()
    {
        // Arrange
        const string payload = "{\"iKey\":\"attacker-supplied\"}";
        SetRequestBody(payload);
        _telemetryRelayService.ForwardAsync(payload, Arg.Any<CancellationToken>()).Returns(false);

        // Act
        var result = await _controller.Track(CancellationToken.None);

        // Assert
        result.Should().BeOfType<AcceptedResult>();
    }
}
