using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics.CodeAnalysis;
using TopAzureFunctions.BL.Interfaces;
using TopAzureFunctions.BL.Services;

namespace TopAzureFunctions.BL
{
    [ExcludeFromCodeCoverage]
    public static class DependencyInjectionExtension
    {
        public static IServiceCollection AddServices(this IServiceCollection serviceCollection)
        {
            serviceCollection.AddTransient<IProcessExternalUsers, ProcessExternalUsers>();
            serviceCollection.AddTransient<IEventSent, EventRedirection>();
            serviceCollection.AddTransient<ITimerFunction, TimerFunctionService>();
            serviceCollection.AddTransient<IDataSyncUpService, DataSyncUpService>();

            return serviceCollection;
        }
    }
}
