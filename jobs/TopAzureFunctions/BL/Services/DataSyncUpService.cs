using deloitte_top_core_framework.HttpClients.Interfaces;
using deloitte_top_core_framework.HttpClients.Models;
using deloitte_top_core_framework.HttpClients.Services;
using deloitte_top_core_framework.servicebus.Models;
using Newtonsoft.Json;
using TopAzureFunctions.BL.Constants;
using TopAzureFunctions.BL.Interfaces;
using TopAzureFunctions.BL.Models;

namespace TopAzureFunctions.BL.Services
{
    public class DataSyncUpService : IDataSyncUpService
    {
        private readonly IGetEventData<LegalEntityRequest> getLEEventData;
        private readonly IGetEventData<DcSyncUpRequest> getDCEventData;
        private readonly IGetEventData<UserSyncUpRequest> getUserEventData;
        private readonly IPushEventData pushEventData;

        public DataSyncUpService(IGetEventData<LegalEntityRequest> _getLEEventData, IGetEventData<DcSyncUpRequest> _getDCEventData,
            IGetEventData<UserSyncUpRequest> _getUserEventData, IPushEventData _pushEventData)
        {
            getDCEventData = _getDCEventData;
            getUserEventData = _getUserEventData;
            getLEEventData = _getLEEventData;
            pushEventData = _pushEventData;
        }

        public async Task ProcessSyncUpRequest(string message, EventMessage eventMessage, EventType eventType)
        {
            switch (eventType)
            {
                case EventType.LEDataSync:
                    eventMessage.Data = JsonConvert.SerializeObject(await getLEEventData.GetDataAsync(message));
                    break;
                case EventType.UserDataSync:
                    eventMessage.Data = JsonConvert.SerializeObject(await getUserEventData.GetDataAsync(message));
                    break;
                case EventType.DCDataSync:
                    eventMessage.Data = JsonConvert.SerializeObject(await getDCEventData.GetDataAsync(message));
                    break;
            }

            await pushEventData.PushData(JsonConvert.SerializeObject(eventMessage));
        }
    }
}
