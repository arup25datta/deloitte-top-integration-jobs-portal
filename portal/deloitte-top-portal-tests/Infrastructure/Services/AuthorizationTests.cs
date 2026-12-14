using deloitte_top_portal.Infrastructure.Interface;
using deloitte_top_portal.Infrastructure.Services;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;


namespace deloitte_top_portal_tests.Infrastructure.Services;

public class AuthorizationServiceTests
{
    private const string ExpDateKey = "exp";

    private readonly ILogger<AuthorizationService> _loggerService;
    private readonly ILoggedOutSessions _loggedOutSessions;

    private readonly IAuthorizationService _authorizationService;

    public AuthorizationServiceTests()
    {
        _loggedOutSessions = Substitute.For<ILoggedOutSessions>();
        _loggerService = Substitute.For<ILogger<AuthorizationService>>();

        _authorizationService = new AuthorizationService(
            _loggedOutSessions,
            _loggerService);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public async Task SignOut_WhenTokenIsNullOrEmpty_ThrowsArgumentNullException(string? token)
    {
        // Arrange
        var claimsPrincipal = AutoFaker.Generate<ClaimsPrincipal>();

        // Act
        var act = () => _authorizationService.SignOut(token, claimsPrincipal);

        // Assert
        await act.Should().ThrowAsync<ArgumentException>().Where(x => x.ParamName == "token");
    }

    [Fact]
    public async Task SignOut_WhenUserIsNull_ThrowsArgumentNullException()
    {
        // Arrange
        var token = AutoFaker.Generate<string>();

        // Act
        var act = () => _authorizationService.SignOut(token, null);

        // Assert
        await act.Should().ThrowAsync<ArgumentNullException>().Where(x => x.ParamName == "user");
    }

    [Fact]
    public async Task SignOut_PositiveFlow_Success()
    {
        // Arrange
        var exp = AutoFaker.Generate<string>();
        var claim = new Claim(ExpDateKey, exp);
        var claimIdentity = new ClaimsIdentity(new[] { claim });
        var claimsPrincipal = new ClaimsPrincipal();
        claimsPrincipal.AddIdentity(claimIdentity);
        var httpContext = new DefaultHttpContext();
        var token = AutoFaker.Generate<string>();

        // Act
        await _authorizationService.SignOut(token, claimsPrincipal);

        // Assert
        _loggerService.Received(1).LogInformation("Token identifier has been updated in Blocked-out collection");
    }

    [Fact]
    public async Task SignOut_WhenSomethingFailed_LogExceptionAndSkipError()
    {
        // Arrange
        var httpContext = new DefaultHttpContext();
        var exp = AutoFaker.Generate<string>();
        var claim = new Claim(ExpDateKey, exp);
        var claimIdentity = new ClaimsIdentity(new[] { claim });
        var claimsPrincipal = new ClaimsPrincipal();
        claimsPrincipal.AddIdentity(claimIdentity);
        var exception = AutoFaker.Generate<Exception>();
        var token = AutoFaker.Generate<string>();
        _loggedOutSessions.UpdateCache(token).Returns(_ => throw exception);

        // Act
        await _authorizationService.SignOut(token, claimsPrincipal);

        // Assert
        _loggerService.Received(1).LogInformation("Token identifier has been updated in Blocked-out collection");
    }
}

