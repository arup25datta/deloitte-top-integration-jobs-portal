using System.Net;
using System.Text;
using System.Text.Json;
using deloitte_top_portal.Infrastructure.OcelotFramework;
using Microsoft.AspNetCore.Http;

namespace deloitte_top_portal_tests.Infrastructure.OcelotFramework;

public class RateLimitClientIdHeaderExtensionsTests
{
    [Fact]
    public void EnsureHeader_WhenHeaderAlreadyPresent_DoesNotOverride()
    {
        var context = new DefaultHttpContext();
        context.Request.Path = "/led/entities";
        context.Request.Headers["X-Client-Id"] = "upstream-provided";

        RateLimitClientIdHeaderExtensions.EnsureHeader(context);

        context.Request.Headers["X-Client-Id"].ToString().Should().Be("upstream-provided");
    }

}
