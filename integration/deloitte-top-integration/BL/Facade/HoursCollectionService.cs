using deloitte_top_core_framework.HttpClients.Interfaces.HrsCollectionFacade;
using deloitte_top_core_framework.HttpClients.Models;
using deloitte_top_core_framework.HttpClients.Models.FormAp.Responses;
using deloitte_top_core_framework.HttpClients.Models.HrsCollectionFacade.Request;
using deloitte_top_core_framework.HttpClients.Models.HrsCollectionFacade.Response;
using deloitte_top_integration.BL.Interfaces;


namespace deloitte_top_integration.BL.Facade
{
    public class HoursCollectionService : IHoursCollectionService
    {
        private readonly IEngagementService _engagementService;
        public HoursCollectionService(IEngagementService engagementService)
        {
            _engagementService = engagementService;
        }

        public async Task<LegalEntityResponse> GetLegalEntitiesbyCountry(LegalEntityListRequest legalEntityListByCountryRequest)
        {

            LegalEntityResponse legalEntitiesListResponse = null!;
            legalEntitiesListResponse = await _engagementService.GetLegalEntitiesbyCountry(legalEntityListByCountryRequest);

            return legalEntitiesListResponse;
        }

        public async Task<TopProfileStatusResponse> GetTopProfileStatus(string formApNumber)
        {

            TopProfileStatusResponse _topProfileStatusResponse = null!;
            _topProfileStatusResponse = await _engagementService.GetTopProfileStatus(formApNumber);

            return _topProfileStatusResponse;
        }

        public async Task<DataResult> SetAssociation(AssociationRequest associationRequest)
        {
            DataResult dataResult = null!;
            dataResult = await _engagementService.SetAssociation(associationRequest);
            return dataResult;
        }

        public async Task<DataResult> UpdateTopStatus(UpdateProfileStatusRequest updateProfileStatusRequest)
        {
            DataResult dataResult = null!;
            dataResult = await _engagementService.UpdateTopStatusforFormAP(updateProfileStatusRequest);
            return dataResult;
        }

        public async Task<DataResult> UpdateProfileInfo(ProfileInformationModel topProfile)
        {
            DataResult dataResult = null!;
            dataResult = await _engagementService.UpdateProfileInfo(topProfile);
            return dataResult;
        }
    }
}
