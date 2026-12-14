using deloitte_top_core_framework.HttpClients.Models;
using deloitte_top_core_framework.HttpClients.Models.FormAp.Responses;
using deloitte_top_core_framework.HttpClients.Models.HrsCollectionFacade.Request;
using deloitte_top_core_framework.HttpClients.Models.HrsCollectionFacade.Response;
using deloitte_top_integration.BL.Interfaces;
using deloitte_top_integration.Infrastructure.Controllers;
using NSubstitute;
using Xunit;

namespace deloitte_top_integration_test.Infrastructure.Controllers
{
    public class ProfileControllerTest
    {
        private readonly IHoursCollectionService _hoursCollectionService;
        public ProfileControllerTest()
        {
            _hoursCollectionService = Substitute.For<IHoursCollectionService>();
        }

        [Fact]
        public async Task GetFirmsByCountry()
        {
            LegalEntityListRequest legalEntityListRequest = new LegalEntityListRequest()
            {
                CountryCode = "US",
                PageNumber = 1,
                PageSize = 10,
                SearchText = "test"

            };
            LegalEntityResponse response = new LegalEntityResponse()
            {
                Firms = new List<LegalEntitiesListResponse>()
                  {
                      new LegalEntitiesListResponse()
                      {
                           CityName="Alabama",
                           CountryCode="US",
                           Description="Test",
                           LegalEntityID=1,
                           LegalEntityName="Test",
                           PCAOBFirmID="10",
                           StateCode="AL"


                      }
                  }
            };
            _hoursCollectionService.GetLegalEntitiesbyCountry(legalEntityListRequest).Returns(response);
            var mainresult = new ProfileController(_hoursCollectionService);
            var result = await mainresult.GetFirmsByCountry(legalEntityListRequest);
            Assert.NotNull(result);

        }

        [Fact]
        public async Task GetTopProfileStatusForFormAp()
        {
            TopProfileStatusResponse response = new TopProfileStatusResponse()
            {
                Initiator = 1,
                TopProfileNumber = "2236",
                TopProfileStatus = "In Progress",
                TopProfileStatusCode = "testTT"
            };
            _hoursCollectionService.GetTopProfileStatus("MAT-US-AP-1817-2023").Returns(response);
            var mainresult = new ProfileController(_hoursCollectionService);
            var result = await mainresult.GetTopProfileStatusForFormAp("MAT-US-AP-1817-2023");
            Assert.NotNull(result);
        }

        [Fact]
        public async Task SetAssociation()
        {
            AssociationRequest associationRequest = new AssociationRequest()
            {
                IsEligible = true,
                ProfileNumber = "FAH-02236"
            };

            DataResult dataResult = new DataResult()
            {
                Message = "Succefull",
                MessageCode = "201",
                Result = 1

            };
            _hoursCollectionService.SetAssociation(associationRequest).Returns(dataResult);
            var mainresult = new ProfileController(_hoursCollectionService);
            var result = await mainresult.SetAssociation(associationRequest);
            Assert.NotNull(result);
        }

        [Fact]
        public async Task UpdateTopStatus()
        {
            UpdateProfileStatusRequest statusRequest = new UpdateProfileStatusRequest()
            {
                ProfileNumber = "test-123",
                StatusGlobalId = "1"
            };
            DataResult dataResult = new DataResult()
            {
                Message = "Profile Updated Succefully",
                MessageCode = "201",
                Result = 1

            };
            _hoursCollectionService.UpdateTopStatus(statusRequest).Returns(dataResult);
            var mainresult = new ProfileController(_hoursCollectionService);
            var result = await mainresult.UpdateTopStatus(statusRequest);
            Assert.NotNull(result);
        }

        [Fact]
        public async Task UpdateProfileInfo()
        {
            ProfileInformationModel profileInformation = new ProfileInformationModel()
            {
                ClientName = "TestClient",
                CIK = "xyz12345",
                ProfileNumber = "100",
                CountryCode = "test123",
                ApprovalDuedate = "10/12/2023",
                //FirmName = "TestFirm",
                FiscalYearEnd = "2024",
                IsProfileEligible = true,
                IssuerName = "Audittest",
                ProfileTeamMembers = new List<ProfileTeamResponse>() {
                    new ProfileTeamResponse()
                    {
                        Email = "test@deloitte.com",
                        FirstName = "AuditTest",
                        LastName = "test",
                        GlobalPersonId = 100,
                        PreferredFullName = "Audit test",
                        RoleGlobalId = 1
                    }
                }
            };
            DataResult dataResult = new DataResult()
            {
                Message = "Profile Updated Succefully",
                MessageCode = "201",
                Result = 1

            };
            _hoursCollectionService.UpdateProfileInfo(profileInformation).Returns(dataResult);
            var mainresult = new ProfileController(_hoursCollectionService);
            var result = await mainresult.UpdateProfileInfo(profileInformation);
            Assert.NotNull(result);

        }

    }
}
