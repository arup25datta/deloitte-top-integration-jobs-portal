using deloitte_top_core_framework.HttpClients.Interfaces.HrsCollectionFacade;
using deloitte_top_core_framework.HttpClients.Models.LegalEntityDetails.Request;
using deloitte_top_integration.BL.Interfaces;
using deloitte_top_integration.BL.Services;
using NSubstitute;
using Xunit;

namespace deloitte_top_integration_test.BL.Services
{
    public class LegalEntityDetailsServiceTest
    {

        private readonly ILegalEntityService _leService;
        private readonly IEngagementService _engagementService;

        public LegalEntityDetailsServiceTest()
        {
            _leService = Substitute.For<ILegalEntityService>();
            _engagementService = Substitute.For<IEngagementService>();
        }

        [Fact]
        public async Task GetLegalEntitiesbyCountry()
        {
            LegalEntityDetailsRequest legalEntityListRequest = new LegalEntityDetailsRequest()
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

        [Fact]
        public async Task GetLegalEntityDetailsbyModifiedDate()
        {
            var res = new LegalEntityDetailsService(_engagementService);
            var resl = await res.GetLegalEntityDetailsbyModifiedDate(DateTime.Now, 1, 1);
            Assert.Null(resl);

        }
    }
}
