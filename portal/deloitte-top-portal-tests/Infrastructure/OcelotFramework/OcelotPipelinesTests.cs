using deloitte_top_portal.Infrastructure.Interface;
using deloitte_top_portal.Infrastructure.OcelotFramework;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Ocelot.Middleware;
using System.Security.Claims;

namespace deloitte_top_portal_tests.Infrastructure.OcelotFramework;

public class OcelotPipelinesTests
{
    [Fact]
    public void UsePreAuthorizationMiddleware_ReturnsOcelotPipelineConfiguration()
    {
        // Act
        var result = OcelotPipelines.UsePreAuthorizationMiddleware();

        // Assert
        result.Should().NotBeNull();
        result.Should().BeOfType<OcelotPipelineConfiguration>();
    }

    [Fact]
    public void UsePreAuthorizationMiddleware_ConfiguresPreAuthorizationMiddleware()
    {
        // Act
        var result = OcelotPipelines.UsePreAuthorizationMiddleware();

        // Assert
        result.PreAuthorizationMiddleware.Should().NotBeNull();
    }

    [Fact]
    public void UsePreAuthorizationMiddleware_WhenCalledMultipleTimes_ReturnsNewInstance()
    {
        // Act
        var result1 = OcelotPipelines.UsePreAuthorizationMiddleware();
        var result2 = OcelotPipelines.UsePreAuthorizationMiddleware();

        // Assert
        result1.Should().NotBeSameAs(result2);
    }

    [Fact]
    public void UsePreAuthorizationMiddleware_ReturnsConfigurationWithMiddleware()
    {
        // Act
        var result = OcelotPipelines.UsePreAuthorizationMiddleware();

        // Assert
        result.Should().BeOfType<OcelotPipelineConfiguration>();
        result.PreAuthorizationMiddleware.Should().NotBeNull();
        result.PreAuthorizationMiddleware.Should().BeAssignableTo<Func<HttpContext, Func<Task>, Task>>();
    }

    [Fact]
    public async Task PreAuthorizationMiddleware_WhenUserNotAuthenticated_CallsNextAndLogsWarning()
    {
        // Arrange
        var configuration = OcelotPipelines.UsePreAuthorizationMiddleware();
        var (context, logger, _) = CreateHttpContextWithServices(isAuthenticated: false);
        var nextCalled = false;

        Task Next()
        {
            nextCalled = true;
            return Task.CompletedTask;
        }

        // Act
        await configuration.PreAuthorizationMiddleware(context, Next);

        // Assert
        nextCalled.Should().BeTrue();
        logger.Received(1).Log(
      LogLevel.Warning,
      Arg.Any<EventId>(),
      Arg.Is<object>(state =>
          state.ToString() != null &&
          state.ToString()!.Contains("Short-circuiting request: Token authentication failed")),
      Arg.Any<Exception?>(),
      Arg.Any<Func<object, Exception?, string>>());
    }

    [Fact]
    public async Task PreAuthorizationMiddleware_WhenUserIdentityIsNull_CallsNextAndLogsWarning()
    {
        // Arrange
        var configuration = OcelotPipelines.UsePreAuthorizationMiddleware();
        var (context, logger, _) = CreateHttpContextWithServices(hasIdentity: false);
        var nextCalled = false;

        Task Next()
        {
            nextCalled = true;
            return Task.CompletedTask;
        }

        // Act
        await configuration.PreAuthorizationMiddleware(context, Next);

        // Assert
        nextCalled.Should().BeTrue();
        logger.Received(1).Log(
      LogLevel.Warning,
      Arg.Any<EventId>(),
      Arg.Is<object>(state =>
          state.ToString() != null &&
          state.ToString()!.Contains("Short-circuiting request: Token authentication failed")),
      Arg.Any<Exception?>(),
      Arg.Any<Func<object, Exception?, string>>());
    }

    [Fact]
    public async Task PreAuthorizationMiddleware_WhenMSALTokenMissingUtiClaim_CallsNextAndLogsWarning()
    {
        // Arrange
        var configuration = OcelotPipelines.UsePreAuthorizationMiddleware();
        var (context, logger, _) = CreateHttpContextWithServices(isAuthenticated: true, hasUtiClaim: false);
        var nextCalled = false;

        Task Next()
        {
            nextCalled = true;
            return Task.CompletedTask;
        }

        // Act
        await configuration.PreAuthorizationMiddleware(context, Next);

        // Assert
        nextCalled.Should().BeTrue();
        logger.Received(1).Log(
     LogLevel.Warning,
     Arg.Any<EventId>(),
     Arg.Is<object>(state =>
         state.ToString() != null &&
         state.ToString()!.Contains("Short-circuiting request: Token uit missing in claims")),
     Arg.Any<Exception?>(),
     Arg.Any<Func<object, Exception?, string>>());
    }

    [Fact]
    public async Task PreAuthorizationMiddleware_WhenMSALTokenHasEmptyUti_CallsNextAndLogsWarning()
    {
        // Arrange
        var configuration = OcelotPipelines.UsePreAuthorizationMiddleware();
        var (context, logger, _) = CreateHttpContextWithServices(isAuthenticated: true, utiValue: string.Empty);
        var nextCalled = false;

        Task Next()
        {
            nextCalled = true;
            return Task.CompletedTask;
        }

        // Act
        await configuration.PreAuthorizationMiddleware(context, Next);

        // Assert
        nextCalled.Should().BeTrue();
        logger.Received(1).Log(
    LogLevel.Warning,
    Arg.Any<EventId>(),
    Arg.Is<object>(state =>
        state.ToString() != null &&
        state.ToString()!.Contains("Short-circuiting request: Token uit missing in claims")),
    Arg.Any<Exception?>(),
    Arg.Any<Func<object, Exception?, string>>());
    }

    [Fact]
    public async Task PreAuthorizationMiddleware_WhenMSALTokenIsValid_CallsNext()
    {
        // Arrange
        var configuration = OcelotPipelines.UsePreAuthorizationMiddleware();
        var (context, _, loggedOutSessions) = CreateHttpContextWithServices(
            isAuthenticated: true,
            hasUtiClaim: true,
            utiValue: "valid-msal-uti-guid");

        loggedOutSessions.IsTokenBlockListed(Arg.Any<string>()).Returns(Task.FromResult(false));
        var nextCalled = false;

        Task Next()
        {
            nextCalled = true;
            return Task.CompletedTask;
        }

        // Act
        await configuration.PreAuthorizationMiddleware(context, Next);

        // Assert
        nextCalled.Should().BeTrue();
        await loggedOutSessions.Received(1).IsTokenBlockListed("valid-msal-uti-guid");
    }

    [Fact]
    public async Task PreAuthorizationMiddleware_WhenMSALTokenIsBlocklisted_DoesNotCallNextAndLogsWarning()
    {
        // Arrange
        var configuration = OcelotPipelines.UsePreAuthorizationMiddleware();
        var (context, logger, loggedOutSessions) = CreateHttpContextWithServices(
            isAuthenticated: true,
            hasUtiClaim: true,
            utiValue: "revoked-msal-uti-guid");

        loggedOutSessions.IsTokenBlockListed("revoked-msal-uti-guid").Returns(Task.FromResult(true));
        var nextCalled = false;

        Task Next()
        {
            nextCalled = true;
            return Task.CompletedTask;
        }

        // Act
        await configuration.PreAuthorizationMiddleware(context, Next);

        // Assert
        nextCalled.Should().BeFalse();
        context.Response.StatusCode.Should().Be(StatusCodes.Status401Unauthorized);
        context.Response.ContentType.Should().Be("text/plain; charset=utf-8");

        context.Response.Body.Position = 0;
        using var reader = new StreamReader(context.Response.Body, leaveOpen: true);
        var responseBody = await reader.ReadToEndAsync();
        responseBody.Should().Be("Token has been revoked.");

        logger.Received(1).Log(
        LogLevel.Warning,
        Arg.Any<EventId>(),
        Arg.Is<object>(state =>
            state.ToString() != null &&
            state.ToString()!.Contains("Short-circuiting request: Token is revoked")),
        Arg.Any<Exception?>(),
        Arg.Any<Func<object, Exception?, string>>());

        
        await loggedOutSessions.Received(1).IsTokenBlockListed("revoked-msal-uti-guid");
    }

    [Fact]
    public async Task PreAuthorizationMiddleware_WhenMSALTokenIsBlocklisted_VerifiesTokenWithLoggedOutSessions()
    {
        // Arrange
        var configuration = OcelotPipelines.UsePreAuthorizationMiddleware();
        var testUti = "test-uti-12345";
        var (context, _, loggedOutSessions) = CreateHttpContextWithServices(
            isAuthenticated: true,
            hasUtiClaim: true,
            utiValue: testUti);

        loggedOutSessions.IsTokenBlockListed(testUti).Returns(Task.FromResult(true));

        Task Next() => Task.CompletedTask;

        // Act
        await configuration.PreAuthorizationMiddleware(context, Next);

        // Assert
        await loggedOutSessions.Received(1).IsTokenBlockListed(testUti);
    }

    [Fact]
    public async Task PreAuthorizationMiddleware_WithValidMSALToken_ExtractsUtiClaimCorrectly()
    {
        // Arrange
        var configuration = OcelotPipelines.UsePreAuthorizationMiddleware();
        var expectedUti = "b3a5f8e2-c1d4-4a7b-9f6e-8d2c3a1b5e7f"; // Typical MSAL UTI format
        var (context, _, loggedOutSessions) = CreateHttpContextWithServices(
            isAuthenticated: true,
            hasUtiClaim: true,
            utiValue: expectedUti);

        loggedOutSessions.IsTokenBlockListed(Arg.Any<string>()).Returns(Task.FromResult(false));

        Task Next() => Task.CompletedTask;

        // Act
        await configuration.PreAuthorizationMiddleware(context, Next);

        // Assert
        await loggedOutSessions.Received(1).IsTokenBlockListed(expectedUti);
    }

    [Theory]
    [InlineData("uti-value-1")]
    [InlineData("a1b2c3d4-e5f6-7890-abcd-ef1234567890")]
    [InlineData("simple-uti")]
    public async Task PreAuthorizationMiddleware_WithDifferentUtiValues_PassesCorrectValueToBlocklistCheck(string utiValue)
    {
        // Arrange
        var configuration = OcelotPipelines.UsePreAuthorizationMiddleware();
        var (context, _, loggedOutSessions) = CreateHttpContextWithServices(
            isAuthenticated: true,
            hasUtiClaim: true,
            utiValue: utiValue);

        loggedOutSessions.IsTokenBlockListed(Arg.Any<string>()).Returns(Task.FromResult(false));

        Task Next() => Task.CompletedTask;

        // Act
        await configuration.PreAuthorizationMiddleware(context, Next);

        // Assert
        await loggedOutSessions.Received(1).IsTokenBlockListed(utiValue);
    }

    [Fact]
    public async Task PreAuthorizationMiddleware_WhenTokenNotBlocklisted_DoesNotLogRevokedWarning()
    {
        // Arrange
        var configuration = OcelotPipelines.UsePreAuthorizationMiddleware();
        var (context, logger, loggedOutSessions) = CreateHttpContextWithServices(
            isAuthenticated: true,
            hasUtiClaim: true,
            utiValue: "valid-uti");

        loggedOutSessions.IsTokenBlockListed(Arg.Any<string>()).Returns(Task.FromResult(false));

        Task Next() => Task.CompletedTask;

        // Act
        await configuration.PreAuthorizationMiddleware(context, Next);

        // Assert
        logger.DidNotReceive().Log(
            LogLevel.Warning,
            Arg.Any<EventId>(),
            Arg.Is<object>(state => (state.ToString() ?? string.Empty).Contains("Token is revoked")),
            Arg.Any<Exception?>(),
            Arg.Any<Func<object, Exception?, string>>());
    }

    /// <summary>
    /// Helper method to create HttpContext with all required services for testing MSAL token validation
    /// </summary>
    private static (HttpContext context, ILogger<Program> logger, ILoggedOutSessions loggedOutSessions) CreateHttpContextWithServices(
        bool isAuthenticated = false,
        bool hasIdentity = true,
        bool hasUtiClaim = false,
        string? utiValue = null)
    {
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();
        var services = new ServiceCollection();

        // Create mocks for required services
        var logger = Substitute.For<ILogger<Program>>();
        var loggedOutSessions = Substitute.For<ILoggedOutSessions>();

        // Register services in DI container
        services.AddSingleton(logger);
        services.AddSingleton(loggedOutSessions);

        context.RequestServices = services.BuildServiceProvider();

        // Setup user identity and claims to simulate MSAL token
        if (hasIdentity)
        {
            var claims = new List<Claim>();

            // Add UTI claim if specified (this is the unique token identifier from MSAL/Azure AD)
            if (hasUtiClaim || !string.IsNullOrEmpty(utiValue))
            {
                claims.Add(new Claim("uti", utiValue ?? "default-uti-value"));
            }

            // Add other typical MSAL claims for realism
            if (isAuthenticated)
            {
                claims.Add(new Claim(ClaimTypes.NameIdentifier, "user-123"));
                claims.Add(new Claim("oid", "object-id-guid")); // Object ID from Azure AD
                claims.Add(new Claim("tid", "tenant-id-guid")); // Tenant ID from Azure AD
            }

            var identity = new ClaimsIdentity(claims, isAuthenticated ? "Bearer" : null);
            context.User = new ClaimsPrincipal(identity);
        }
        else
        {
            context.User = new ClaimsPrincipal();
        }

        return (context, logger, loggedOutSessions);
    }
}
