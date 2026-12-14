using deloitte_top_core_framework.HttpClients.Models;
using deloitte_top_core_framework.servicebus.Models;
using TopAzureFunctions.BL.Constants;

namespace TopAzureFunctions.BL.Interfaces
{
    public interface IDataSyncUpService
    {
        Task ProcessSyncUpRequest(string message, EventMessage eventMessage, EventType eventType);
    }
}