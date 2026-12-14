namespace deloitte_top_portal.Infrastructure.Controllers;

public static class DependencyInjectionExtensions
{
    public static IServiceCollection AddAPIGatewayControllers(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddControllers();
        return serviceCollection;
    }
}
