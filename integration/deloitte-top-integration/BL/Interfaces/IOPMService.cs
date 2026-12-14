using deloitte_top_core_framework.HttpClients.OPM.Request;
using deloitte_top_core_framework.HttpClients.OPM.Response;
using deloitte_top_integration.BL.Models.DTO.Response.OPM;

namespace deloitte_top_integration.BL.Interfaces
{
    public interface IOPMService
    {
        public Task<List<GlobalPersonIdResponseDto>> GetGlobalEmployeeBySearch(GlobalEmployeeFetchCriteriaModel criteria);
        public Task<List<GlobalPersonIdResponseDto>> GetGlobalEmployeesByEmailID(GlobalEmployeeFetchEmailModel criteria);
        public Task<bool> OPMSyncupLEFAH();
    }
}
