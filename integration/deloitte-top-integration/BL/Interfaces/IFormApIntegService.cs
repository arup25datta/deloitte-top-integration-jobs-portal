using deloitte_top_core_framework.HttpClients.Models.FormAp.Requests;
using deloitte_top_core_framework.HttpClients.Models.FormAp.Responses;
using deloitte_top_integration.BL.Models.DTO.Response.FormAp;

namespace deloitte_top_integration.BL.Interfaces
{
    public interface IFormApIntegService
    {
        Task<FormApResponseDto> GetFormApInfoByFormApNumber(string formApNumber, string email);

        Task<FormApStatusResponse> GetFormApStatus(string formApNumber);

        Task<string> AssociateWithFormAp(TopFormApAssociationRequest topFormApAssociationRequest);

        Task<string> PushOafHoursSummary(TopHoursSummary topHoursSummary);

        Task<string> SyncLegalEntity(UpdateLegalEntityRequest updateLegalEntityRequest);
    }
}
