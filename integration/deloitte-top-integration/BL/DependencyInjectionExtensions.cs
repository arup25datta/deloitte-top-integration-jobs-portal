using deloitte_top_integration.BL.Facade;
using deloitte_top_integration.BL.Interfaces;
using IV2 = deloitte_top_integration.BL.Interfaces.V2;
using deloitte_top_integration.BL.Services;
using SV2 = deloitte_top_integration.BL.Services.V2;
using Microsoft.AspNetCore.Mvc;

namespace deloitte_top_integration.BL
{
    public static class DependencyInjectionExtensions
    {
        public static IServiceCollection AddBL(this IServiceCollection serviceCollection)
        {
            serviceCollection.AddScoped<IAuditAnalyticsService, AuditAnalyticsService>();
            serviceCollection.AddScoped<IOPMService, OPMService>();
            serviceCollection.AddScoped<IFormApIntegService, FormApIntegService>();
            serviceCollection.AddScoped<IHoursCollectionService, HoursCollectionService>();
            serviceCollection.AddScoped<ILegalEntityService, LegalEntityDetailsService>();
            //V2 start
            serviceCollection.AddScoped<IV2.ILegalEntityService, SV2.LegalEntityDetailsService>();
            //V2 end
            return serviceCollection;
        }

        public static IServiceCollection AddCustomBadRequest(this IServiceCollection serviceCollection)
        {
            serviceCollection.Configure<ApiBehaviorOptions>(a =>
            {
                a.InvalidModelStateResponseFactory = context =>
                {
                    var problemDetails = new CustomBadRequest(context);

                    return new BadRequestObjectResult(problemDetails)
                    {
                        ContentTypes = { "application / problem + json", "application / problem + xml" }
                    };
                };
            });
            return serviceCollection;
        }
    }
}
