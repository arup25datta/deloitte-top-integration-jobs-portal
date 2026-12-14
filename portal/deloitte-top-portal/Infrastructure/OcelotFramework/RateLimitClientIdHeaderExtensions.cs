namespace deloitte_top_portal.Infrastructure.OcelotFramework;

public static class RateLimitClientIdHeaderExtensions
{
    private const string ClientIdHeaderName = "X-Client-Id";

    public static IApplicationBuilder UseRateLimitClientIdHeader(this IApplicationBuilder app)
    {
        _ = app ?? throw new ArgumentNullException(nameof(app));

        return app.Use(async (context, next) =>
        {
            if (PathStartsWith(context.Request.Path.Value ?? "/"))
            {
                EnsureHeader(context);
            }

            await next();
        });
    }

    public static void EnsureHeader(HttpContext context)
    {
        _ = context ?? throw new ArgumentNullException(nameof(context));

        if (HasHeader(context))
        {
            return;
        }

        context.Request.Headers[ClientIdHeaderName] = "portal-web-ui";
    }

    private static bool PathStartsWith(string path)
        => path.StartsWith("/led", StringComparison.OrdinalIgnoreCase)
            || path.StartsWith("/hc", StringComparison.OrdinalIgnoreCase)
            || path.StartsWith("/hub", StringComparison.OrdinalIgnoreCase);

    private static bool HasHeader(HttpContext context)
        => context.Request.Headers.TryGetValue(ClientIdHeaderName, out var value)
            && !string.IsNullOrWhiteSpace(value.ToString());
}
