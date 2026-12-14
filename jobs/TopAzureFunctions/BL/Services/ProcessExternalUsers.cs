using deloitte_top_core_framework.HttpClients.Interfaces;
using TopAzureFunctions.BL.Interfaces;
using TopAzureFunctions.BL.Models;

namespace TopAzureFunctions.BL.Services
{
    public class ProcessExternalUsers : IProcessExternalUsers
    {
        private readonly IJobServices _jobServices;
        public ProcessExternalUsers(IJobServices jobServices)
        {
            _jobServices = jobServices;
        }

        public async Task ProcessExternalUsersInCIAM(CIAMModel cIAMModel)
        {
            await _jobServices.ProcessCIAMEmail(cIAMModel);
        }
    }
}
