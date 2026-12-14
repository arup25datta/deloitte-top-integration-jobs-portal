using MediatR;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using TopAzureFunctions.BL.Interfaces;

namespace TopAzureFunctions.Functions
{
    public class FunctionServiceBusQueueTrigger
    {
        private readonly ILogger<FunctionServiceBusQueueTrigger> _logger;
        private readonly IEventSent _eventSent;
        public FunctionServiceBusQueueTrigger(IEventSent eventSent, ILogger<FunctionServiceBusQueueTrigger> logger)
        {
            _eventSent = eventSent;
            _logger = logger;
        }

        [Function("PCAOB-Notification")]
        public async Task PCAOBNotification([ServiceBusTrigger("pcaobtop-cloud-client-notification", Connection = "ServiceBusConnString")] string myQueueItem)
        {
            _logger.LogInformation("pcaobtop-cloud-client-notification called" + myQueueItem);
            await _eventSent.CallEvent(myQueueItem);
        }


        [Function("TopEventQueue")]
        public async Task TopEventQueue([ServiceBusTrigger("top-event-queue", Connection = "ServiceBusConnString")] string myQueueItem)
        {
            _logger.LogInformation("RollForward first step" + myQueueItem);
            await _eventSent.CallEvent(myQueueItem);
        }
    }
}
