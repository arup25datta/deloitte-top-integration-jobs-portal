using deloitte_top_core_framework.HttpClients.Interfaces;
using deloitte_top_core_framework.HttpClients.Jobs;
using Microsoft.Extensions.Logging;
using TopAzureFunctions.BL.Constants;
using TopAzureFunctions.BL.Interfaces;
using TopAzureFunctions.Functions;

namespace TopAzureFunctions.BL.Services
{
    public class TimerFunctionService : ITimerFunction
    {
        private readonly IJobServices _jobServices;
        private readonly ILogger<TimerFunctionService> _logger;
        public TimerFunctionService(IJobServices jobServices, ILogger<TimerFunctionService> logger)
        {
            _jobServices = jobServices;
            _logger = logger;
        }
        public async Task FormAPDueDateAlert()
        {
            await _jobServices.FormAPDueDateAlert();
        }

        public async Task SendReminderForDraft()
        {
            await _jobServices.SendDraftReminder();
        }
        public async Task OPMSyncupLEFAH()
        {
            await _jobServices.OPMSyncupLEFAH();
        }
        public async Task ReviewPeriodCreationTask()
        {
            if (await _jobServices.LEAppServiceAPI(InternalAPI.ReviewPeriodCreation_ep) == System.Net.HttpStatusCode.OK)
            {
                _logger.LogInformation("Review period created successfully.");
            }
            else
            {
                _logger.LogError("Review period creation failed.");
                throw new Exception("Internal server error. ReviewPeriodCreationJob failed");
            }
        }

        public async Task AdjustDocumentationReminderTask()
        {
            if (await _jobServices.LEAppServiceAPI(InternalAPI.AdjustDocumentation_ep) == System.Net.HttpStatusCode.OK)
            {
                _logger.LogInformation("LE Adjust Documentation Reminder email created successfully, and message has been pushed to the queue.");
            }
            else
            {
                _logger.LogError("LE Adjust Documentation Reminder email creation failed.");
                throw new Exception("Internal server error. AdjustDocumentationReminderJob failed");
            }
        }

        public async Task ChangeRequestDraftReminderTask()
        {
            if (await _jobServices.LEAppServiceAPI(InternalAPI.CRDraftReminder_ep) == System.Net.HttpStatusCode.OK)
            {
                _logger.LogInformation("Change Requst - ADD LE in Draft more than 30 days Reminder email created successfully, and message has been pushed to the queue.");
            }
            else
            {
                _logger.LogError("Change Requst - ADD LE in Draft Reminder email creation failed.");
                throw new Exception("Internal server error. ChangeRequestDraftReminderJob failed");
            }
        }


    }
}
