using deloitte_top_portal.Infrastructure.Interface;
using Ocelot.Middleware;

namespace deloitte_top_portal.Infrastructure.OcelotFramework;

public class OcelotPipelines
{
    public static OcelotPipelineConfiguration UsePreAuthorizationMiddleware()
    {
        return new OcelotPipelineConfiguration
        {
            PreAuthorizationMiddleware = async (context, next) =>
            {
                var _logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
                var _loggedOutSessions = context.RequestServices.GetRequiredService<ILoggedOutSessions>();

                // If user is not authenticated nothing to do
                if (context.User.Identity == null || !context.User.Identity.IsAuthenticated)
                {
                    _logger.LogWarning("Short-circuiting request: Token authentication failed");
                    await next.Invoke();
                    return;
                }

                // User is authenticated but Claims doesn't have Token Unique ID nothing to do
                string TokenUniqueID = context.User.FindFirst("uti")?.Value.ToString() ?? string.Empty;
                if (string.IsNullOrEmpty(TokenUniqueID))
                {
                    _logger.LogWarning("Short-circuiting request: Token uit missing in claims");
                    await next.Invoke();
                    return;
                }

                // Pen-test observation - check token uti in blocked list collection in Redis cache
                if (await _loggedOutSessions.IsTokenBlockListed(TokenUniqueID))
                {
                    _logger.LogWarning("Short-circuiting request: Token is revoked");
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    context.Response.ContentType = "text/plain; charset=utf-8";
                    await context.Response.WriteAsync("Token has been revoked.");
                    return;
                }

                await next.Invoke();
            }
        };
    }
}
