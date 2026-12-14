
using deloitte_top_core_framework.HttpClients.Models;
using deloitte_top_core_framework.HttpClients.Models.FormAp.Responses;
using deloitte_top_core_framework.HttpClients.Models.HrsCollectionFacade.Request;
using deloitte_top_core_framework.HttpClients.Models.HrsCollectionFacade.Response;

namespace deloitte_top_integration.BL.Interfaces
{
    public interface IHoursCollectionService
    {
        Task<LegalEntityResponse> GetLegalEntitiesbyCountry(LegalEntityListRequest legalEntityListByCountryRequest);

        Task<TopProfileStatusResponse> GetTopProfileStatus(string formApNumber);

        Task<DataResult> SetAssociation(AssociationRequest associationRequest);

        Task<DataResult> UpdateTopStatus(UpdateProfileStatusRequest updateProfileStatusRequest);

        Task<DataResult> UpdateProfileInfo(ProfileInformationModel topProfile);
    }
}
