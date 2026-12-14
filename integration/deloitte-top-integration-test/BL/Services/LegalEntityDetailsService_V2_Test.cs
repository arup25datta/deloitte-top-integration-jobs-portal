using deloitte_top_core_framework.HttpClients.Interfaces.V2.HrsCollectionFacade;
using deloitte_top_core_framework.HttpClients.Models.V2.LegalEntityDetails.Request;
using deloitte_top_integration.BL.Interfaces.V2;
using deloitte_top_integration.BL.Services.V2;
using NSubstitute;
using Xunit;

namespace deloitte_top_integration_test.BL.Services
{
    public class LegalEntityDetailsService_V2_Test
    {

        private readonly ILegalEntityService _leService;
        private readonly IEngagementService _engagementService;

        public LegalEntityDetailsService_V2_Test()
        {
            _leService = Substitute.For<ILegalEntityService>();
            _engagementService = Substitute.For<IEngagementService>();
        }

        [Fact]
        public async Task GetLegalEntitiesbyCountry()
        {
            LEDetailsRequest legalEntityListRequest = new LEDetailsRequest()
            {
                IsDTTLNetwork = true,
                PageNumber = 1,
                PageSize = 1,
                SearchText = "testentity"
            };

            var res = new LegalEntityDetailsService(_engagementService);
            var resl = await res.GetLegalEntityDetails(legalEntityListRequest);
            Assert.Null(resl);

        }
    }
}
