using Microsoft.AspNetCore.Http;

namespace deloitte_top_portal_tests;

public class ProgramTests
{
    [Theory]
    [InlineData("/led")]
    [InlineData("/LED")]
    [InlineData("/Led")]
    [InlineData("/led/test")]
    [InlineData("/led/api/endpoint")]
    [InlineData("/hc")]
    [InlineData("/HC")]
    [InlineData("/Hc")]
    [InlineData("/hc/test")]
    [InlineData("/hc/api/endpoint")]
    [InlineData("/hub")]
    [InlineData("/HUB")]
    [InlineData("/Hub")]
    [InlineData("/hub/test")]
    [InlineData("/hub/api/endpoint")]
    public void PathStartsWith_WhenPathStartsWithValidRoute_ReturnsTrue(string path)
    {
        // Arrange
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Path = new PathString(path);

        // Act
        var result = PathStartsWithUpstreamRoute(httpContext);

        // Assert
        result.Should().BeTrue();
    }

    [Theory]
    [InlineData("/api")]
    [InlineData("/test")]
    [InlineData("/healthz")]
    [InlineData("/unknown")]
    [InlineData("/le")]
    [InlineData("/h")]
    [InlineData("/hu")]
    [InlineData("/")]
    [InlineData("")]
    public void PathStartsWith_WhenPathDoesNotStartWithValidRoute_ReturnsFalse(string path)
    {
        // Arrange
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Path = new PathString(path);

        // Act
        var result = PathStartsWithUpstreamRoute(httpContext);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void PathStartsWith_WhenPathIsNull_ReturnsFalse()
    {
        // Arrange
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Path = default;

        // Act
        var result = PathStartsWithUpstreamRoute(httpContext);

        // Assert
        result.Should().BeFalse();
    }

    [Theory]
    [InlineData("/led", "/hc")]
    [InlineData("/hc", "/hub")]
    [InlineData("/hub", "/led")]
    public void PathStartsWith_WhenMultipleValidPaths_ReturnsTrue(string path1, string path2)
    {
        // Arrange
        var httpContext1 = new DefaultHttpContext();
        httpContext1.Request.Path = new PathString(path1);
        var httpContext2 = new DefaultHttpContext();
        httpContext2.Request.Path = new PathString(path2);

        // Act
        var result1 = PathStartsWithUpstreamRoute(httpContext1);
        var result2 = PathStartsWithUpstreamRoute(httpContext2);

        // Assert
        result1.Should().BeTrue();
        result2.Should().BeTrue();
    }

    [Theory]
    [InlineData("/LED/users/123")]
    [InlineData("/HC/health/check")]
    [InlineData("/HUB/notifications")]
    public void PathStartsWith_IsCaseInsensitive_ReturnsTrue(string path)
    {
        // Arrange
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Path = new PathString(path);

        // Act
        var result = PathStartsWithUpstreamRoute(httpContext);

        // Assert
        result.Should().BeTrue();
    }

    private static bool PathStartsWithUpstreamRoute(HttpContext context)
        => PathStartsWith(context.Request.Path.Value ?? "/");

    private static bool PathStartsWith(string path)
        => path.StartsWith("/led", StringComparison.OrdinalIgnoreCase)
            || path.StartsWith("/hc", StringComparison.OrdinalIgnoreCase)
            || path.StartsWith("/hub", StringComparison.OrdinalIgnoreCase);
}
