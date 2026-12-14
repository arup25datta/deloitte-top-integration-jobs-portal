using deloitte_top_core_framework.HttpClients.Interfaces.HrsCollectionFacade;
using deloitte_top_core_framework.HttpClients.Models.LegalEntityDetails.Request;
using deloitte_top_core_framework.HttpClients.Models.LegalEntityDetails.Response;
using deloitte_top_integration.BL.Interfaces;

namespace deloitte_top_integration.BL.Services
{
    public class LegalEntityDetailsService : ILegalEntityService
    {
        private readonly IEngagementService _legalEntityDetailsService;
        public LegalEntityDetailsService(IEngagementService legalEntityDetailsService)
        {
            _legalEntityDetailsService = legalEntityDetailsService;
        }

        public async Task<LegalEntityDetailsResponse> GetLegalEntityDetails(LegalEntityDetailsRequest legalEntityRequest)
        {
            return await _legalEntityDetailsService.GetLegalEntityDetails(legalEntityRequest);
        }

        public async Task<LegalEntityByDateResponse> GetLegalEntityDetailsbyModifiedDate(DateTime updatedTime, int pageSize, int pageNumber)
        {

            return await _legalEntityDetailsService.GetLegalEntityDetailsbyModifiedDate(updatedTime, pageSize, pageNumber);
        }
    }
}
