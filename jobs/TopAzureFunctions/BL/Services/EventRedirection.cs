using deloitte_top_core_framework.HttpClients.Interfaces;
using deloitte_top_core_framework.HttpClients.Models;
using deloitte_top_core_framework.servicebus.Models;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using TopAzureFunctions.BL.Constants;
using TopAzureFunctions.BL.Interfaces;
using TopAzureFunctions.BL.Models;

namespace TopAzureFunctions.BL.Services
{
    public class EventRedirection : IEventSent
    {
        private readonly IProcessExternalUsers _processExternalUsers;
        private readonly IRollForwardService _rollForwardService;
        private readonly IDataSyncUpService _dataSyncUpService;
        private readonly IAnnualRequest _annualRequestService;
        private EventMessage eventMessage;
        private readonly IJobServices _jobServices;
        private readonly ILogger<EventRedirection> _logger;

        public EventRedirection(IProcessExternalUsers processExternalUsers, IRollForwardService rollForwardService, IDataSyncUpService dataSyncUpService, IAnnualRequest annualRequestService, ILogger<EventRedirection> logger, IJobServices jobServices)
        {
            _processExternalUsers = processExternalUsers;
            _rollForwardService = rollForwardService;
            eventMessage = new EventMessage();
            _dataSyncUpService = dataSyncUpService;
            _annualRequestService = annualRequestService;
            _logger = logger;
            _jobServices = jobServices;
        }
        public async Task CallEvent(string Message)
        {
            eventMessage = JsonConvert.DeserializeObject<EventMessage>(Message);
            string eventType = eventMessage.EventType;
            EventType name;

            if (Enum.TryParse(eventType, out name))
            {
                switch (name)
                {
                    case EventType.CIAM:
                        var cIAMModel = JsonConvert.DeserializeObject<CIAMModel>(eventMessage.Data.ToString());
                        await _processExternalUsers.ProcessExternalUsersInCIAM(cIAMModel);
                        break;
                    case EventType.RollForward:
                        var rollForwardReq = JsonConvert.DeserializeObject<RollforwardTopRecordRequest>(eventMessage.Data);
                        await _rollForwardService.RollForwardTopRecord(rollForwardReq);
                        break;
                    case EventType.LEDataSync:
                        await _dataSyncUpService.ProcessSyncUpRequest(Message, eventMessage, EventType.LEDataSync);
                        break;
                    case EventType.UserDataSync:
                        await _dataSyncUpService.ProcessSyncUpRequest(Message, eventMessage, EventType.UserDataSync);
                        break;
                    case EventType.DCDataSync:
                        await _dataSyncUpService.ProcessSyncUpRequest(Message, eventMessage, EventType.DCDataSync);
                        break;
                    case EventType.AnnualRequestQueueJob:
                        await _annualRequestService.ProcessMFReviewWorflowDetails(Message);
                        break;
                    case EventType.FAHEmailTrigger:
                        _logger.LogInformation("Before Push FAHEmailTrigger called");
                        await _jobServices.ProcessHoursCollectionEmail();
                        _logger.LogInformation("After push  FAHEmailTrigger called");
                        break;
                    case EventType.LEDEmailTrigger:
                        _logger.LogInformation("Before Push LEDEmailTrigger called");
                        await _jobServices.ProcessLEDEmail();
                        _logger.LogInformation("After push  LEDEmailTrigger called");
                        break;

                }
            }
        }
    }
}
