using deloitte_top_portal.Infrastructure.Controllers;
using deloitte_top_portal.Infrastructure.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace deloitte_top_portal_tests.Infrastructure.Controllers;

public class AuthorizationControllerTests
{
    private readonly IAuthorizationService _authorizationService;
    private readonly AuthorizationController _controller;

    public AuthorizationControllerTests()
    {
        _authorizationService = Substitute.For<IAuthorizationService>();
        _controller = new AuthorizationController(_authorizationService);
    }

    [Fact]
    public void SignIn_ReturnsOkResult()
    {
        // Act
        var result = _controller.SignIn();

        // Assert
        result.Should().BeOfType<OkResult>();
    }

    [Fact]
    public async Task SignOut_WhenCalled_ReturnsOkResult()
    {
        // Arrange
        var token = "Bearer test-token";
        var claimsPrincipal = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim("uti", "unique-token-id")
        }));

        var httpContext = new DefaultHttpContext();
        httpContext.Request.Headers["Authorization"] = token;
        httpContext.User = claimsPrincipal;

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = httpContext
        };

        // Act
        var result = await _controller.SignOut();

        // Assert
        result.Should().BeOfType<OkResult>();
    }

    [Fact]
    public async Task SignOut_WhenCalled_CallsAuthorizationServiceSignOut()
    {
        // Arrange
        var token = "Bearer test-token";
        var claimsPrincipal = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim("uti", "unique-token-id")
        }));

        var httpContext = new DefaultHttpContext();
        httpContext.Request.Headers["Authorization"] = token;
        httpContext.User = claimsPrincipal;

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = httpContext
        };

        // Act
        await _controller.SignOut();

        // Assert
        await _authorizationService.Received(1).SignOut(
            Arg.Is<string>(t => t == token),
            Arg.Is<ClaimsPrincipal>(u => u == claimsPrincipal));
    }

    [Fact]
    public async Task SignOut_WhenAuthorizationServiceThrowsException_ThrowsException()
    {
        // Arrange
        var token = "Bearer test-token";
        var claimsPrincipal = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim("uti", "unique-token-id")
        }));

        var httpContext = new DefaultHttpContext();
        httpContext.Request.Headers["Authorization"] = token;
        httpContext.User = claimsPrincipal;

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = httpContext
        };

        var exception = new Exception("Test exception");
        _authorizationService.SignOut(Arg.Any<string>(), Arg.Any<ClaimsPrincipal>())
            .Returns(Task.FromException(exception));

        // Act
        var act = async () => await _controller.SignOut();

        // Assert
        await act.Should().ThrowAsync<Exception>().WithMessage("Test exception");
    }

    [Fact]
    public async Task SignOut_WithEmptyAuthorizationHeader_CallsServiceWithEmptyString()
    {
        // Arrange
        var claimsPrincipal = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim("uti", "unique-token-id")
        }));

        var httpContext = new DefaultHttpContext();
        httpContext.User = claimsPrincipal;

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = httpContext
        };

        // Act
        await _controller.SignOut();

        // Assert
        await _authorizationService.Received(1).SignOut(
            Arg.Is<string>(t => t == string.Empty),
            Arg.Any<ClaimsPrincipal>());
    }
}
