using deloitte_top_core_framework.HttpClients.Models.LegalEntityDetails.Request;
using deloitte_top_core_framework.HttpClients.Models.LegalEntityDetails.Response;


namespace deloitte_top_integration.BL.Interfaces
{
    public interface ILegalEntityService
    {
        Task<LegalEntityDetailsResponse> GetLegalEntityDetails(LegalEntityDetailsRequest legalEntityRequest);
        Task<LegalEntityByDateResponse> GetLegalEntityDetailsbyModifiedDate(DateTime updatedTime, int pageSize, int pageNumber);
    }
}
