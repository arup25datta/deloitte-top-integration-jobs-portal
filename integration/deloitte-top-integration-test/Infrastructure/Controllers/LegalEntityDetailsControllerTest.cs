using deloitte_top_core_framework.HttpClients.Models.LegalEntityDetails.Request;
using deloitte_top_core_framework.HttpClients.Models.LegalEntityDetails.Response;
using deloitte_top_integration.BL.Interfaces;
using deloitte_top_integration.Infrastructure.Controllers;
using NSubstitute;
using Xunit;

namespace deloitte_top_integration_test.Infrastructure.Controllers
{
    public class LegalEntityDetailsControllerTest
    {
        private readonly ILegalEntityService _legalEntityDetailsService;
        public LegalEntityDetailsControllerTest()
        {
            _legalEntityDetailsService = Substitute.For<ILegalEntityService>();
        }

        [Fact]
        public async Task GetLegalEntityDetails()
        {
            LegalEntityDetailsRequest legalEntityListRequest = new LegalEntityDetailsRequest()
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

        [Fact]
        public async Task GetLegalEntitychanges()
        {
            LegalEntityDetailsRequest legalEntityListRequest = new LegalEntityDetailsRequest()
            {
                IsDTTLNetwork = true,
                PageNumber = 1,
                PageSize = 10,
                SearchText = "test"

            };
            LegalEntityByDateResponse response = new LegalEntityByDateResponse()
            {
                Firms = new List<FirmDetails>()
                  {
                      new FirmDetails()
                      {
                           LegalEntityId=1,
                           LegalEntityName="Test",
                      }
                  }
            };
            _legalEntityDetailsService.GetLegalEntityDetailsbyModifiedDate(DateTime.Now, 1, 1).Returns(response);
            var mainresult = new LegalEntityController(_legalEntityDetailsService);
            var result = await mainresult.GetLegalEntitychanges(DateTime.Now, 1, 1);
            Assert.NotNull(result);
        }
    }
}
