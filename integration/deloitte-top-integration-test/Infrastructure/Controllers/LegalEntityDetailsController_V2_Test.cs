using deloitte_top_core_framework.HttpClients.Models.V2.LegalEntityDetails.Request;
using deloitte_top_core_framework.HttpClients.Models.V2.LegalEntityDetails.Response;
using deloitte_top_integration.BL.Interfaces.V2;
using deloitte_top_integration.Infrastructure.Controllers.V2;
using NSubstitute;
using Xunit;

namespace deloitte_top_integration_test.Infrastructure.Controllers
{
    public class LegalEntityDetailsController_V2_Test
    {
        private readonly ILegalEntityService _legalEntityDetailsService;
        public LegalEntityDetailsController_V2_Test()
        {
            _legalEntityDetailsService = Substitute.For<ILegalEntityService>();
        }

        [Fact]
        public async Task GetLegalEntityDetails()
        {
            LEDetailsRequest legalEntityListRequest = new LEDetailsRequest()
            {
                IsDTTLNetwork = true,
                PageNumber = 1,
                PageSize = 10,
                SearchText = "test"

            };
            LegalEntityDetailsResponse response = new LegalEntityDetailsResponse()
            {
                TotalItems = 1,
                Firms = new List<FirmDetails>()
                  {
                      new FirmDetails()
                      {
                           CityName="Alabama",
                           CountryCode="US",
                           LegalEntityId=1,
                           LegalEntityName="Test",
                      }
                  }
            };
            _legalEntityDetailsService.GetLegalEntityDetails(legalEntityListRequest).Returns(response);
            var mainresult = new LegalEntityController(_legalEntityDetailsService);
            var result = await mainresult.GetLegalEntityDetails(legalEntityListRequest);
            Assert.NotNull(result);
        }
    }
}
