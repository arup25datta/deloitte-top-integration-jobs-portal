using deloitte_top_core_framework.HttpClients.OPM;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Net.Http;
using TopAzureFunctions.BL.Interfaces;

namespace TopAzureFunctions.Functions
{
    public class FunctionTimerTrigger
    {
        private readonly ILogger<FunctionTimerTrigger> _logger;
        private readonly ITimerFunction _timerFunction;
        private readonly IConfiguration _configuration;

        public FunctionTimerTrigger(ILogger<FunctionTimerTrigger> logger, ITimerFunction timerFunction, IConfiguration configuration)
        {
            _logger = logger;
            _timerFunction = timerFunction;
            _configuration = configuration;
        }

        [Function("FormAPDueNotification")]
        public async Task FormAPDueNotification([TimerTrigger("%FormAPDueDateAlertDaily%")] string myTimer)
        {
            await _timerFunction.FormAPDueDateAlert();
            _logger.LogInformation($"FormAPDueDateAlert function executed at: {DateTime.Now}");
        }

        [Function("SendReminderForDraft")]
        public async Task SendReminderForDraft([TimerTrigger("%FormAPDueDateAlertDaily%")] string myTimer)
        {
            await _timerFunction.SendReminderForDraft();
            _logger.LogInformation($"SendReminderForDraft function executed at: {DateTime.Now}");
        }
        [Function("LEFAHUsersOPMSyncUP")]
        public async Task LEFAHUsersOPMSyncUP([TimerTrigger("%OPMSyncUpWithLEFAH%")] string myTimer)
        {
            _logger.LogInformation($"LEFAHUsersOPMSyncUP function Started at: {DateTime.Now}");
            await _timerFunction.OPMSyncupLEFAH();
            _logger.LogInformation($"LEFAHUsersOPMSyncUP function executed at: {DateTime.Now}");
        }

        [Function("ReviewPeriodCreationJob")]
        public async Task YearEndTask([TimerTrigger("%schReviewPeriodCreation%")] string myTimer)
        {
            await _timerFunction.ReviewPeriodCreationTask();
        }

        [Function("AdjustDocumentationReminderJob")]
        public async Task AdjustDocumentationReminderJob([TimerTrigger("%schAdjustDocumentationReminder%")] string myTimer)
        {
            await _timerFunction.AdjustDocumentationReminderTask();
        }

        [Function("ChangeRequestDraftReminderJob")]
        public async Task ChangeRequestDraftReminderJob([TimerTrigger("%schAdjustDocumentationReminder%")] string myTimer)
        {
            await _timerFunction.ChangeRequestDraftReminderTask();
        }

    }
}
