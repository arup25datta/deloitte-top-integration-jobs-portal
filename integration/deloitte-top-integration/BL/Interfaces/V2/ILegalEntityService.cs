using deloitte_top_core_framework.HttpClients.Models.V2.LegalEntityDetails.Request;
using deloitte_top_core_framework.HttpClients.Models.V2.LegalEntityDetails.Response;


namespace deloitte_top_integration.BL.Interfaces.V2
{
    public interface ILegalEntityService
    {
        Task<LegalEntityDetailsResponse> GetLegalEntityDetails(LEDetailsRequest legalEntityRequest);
    }
}
