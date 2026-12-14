using deloitte_top_core_framework.HttpClients.Interfaces.V2.HrsCollectionFacade;
using deloitte_top_core_framework.HttpClients.Models.V2.LegalEntityDetails.Request;
using deloitte_top_core_framework.HttpClients.Models.V2.LegalEntityDetails.Response;
using deloitte_top_integration.BL.Interfaces.V2;

namespace deloitte_top_integration.BL.Services.V2
{
    public class LegalEntityDetailsService : ILegalEntityService
    {
        private readonly IEngagementService _legalEntityDetailsService;
        public LegalEntityDetailsService(IEngagementService legalEntityDetailsService)
        {
            _legalEntityDetailsService = legalEntityDetailsService;
        }

        public async Task<LegalEntityDetailsResponse> GetLegalEntityDetails(LEDetailsRequest legalEntityRequest)
        {

            LegalEntityDetailsResponse legalEntitiesResponse = null;
            legalEntitiesResponse = await _legalEntityDetailsService.GetLegalEntityDetails(legalEntityRequest);

            return legalEntitiesResponse;
        }
    }
}
