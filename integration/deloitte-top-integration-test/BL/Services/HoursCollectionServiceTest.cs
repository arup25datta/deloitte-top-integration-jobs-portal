using deloitte_top_core_framework.HttpClients.Models.HrsCollectionFacade.Request;
using deloitte_top_core_framework.HttpClients.Interfaces.HrsCollectionFacade;
using deloitte_top_core_framework.HttpClients.Models;
using deloitte_top_core_framework.HttpClients.Models.FormAp.Responses;
using deloitte_top_integration.BL.Facade;
using deloitte_top_integration.BL.Interfaces;
using NSubstitute;
using Xunit;

namespace deloitte_top_integration_test.BL.Services
{
    public class HoursCollectionServiceTest
    {

        private readonly IHoursCollectionService _hcService;
        private readonly IEngagementService _engagementService;

        public HoursCollectionServiceTest()
        {
            _hcService = Substitute.For<IHoursCollectionService>();
            _engagementService = Substitute.For<IEngagementService>();
        }

        [Fact]
        public async Task GetLegalEntitiesbyCountry()
        {
            LegalEntityListRequest legalEntityListRequest = new LegalEntityListRequest()
            {
                CountryCode = "testT",
                PageNumber = 1,
                PageSize = 1,
                SearchText = "testentity"
            };

            var res = new HoursCollectionService(_engagementService);
            var resl = await res.GetLegalEntitiesbyCountry(legalEntityListRequest);
            Assert.Null(resl);

        }

        [Fact]
        public async Task GetTopProfileStatus()
        {
            var res = new HoursCollectionService(_engagementService);
            var resl = await res.GetTopProfileStatus("Ap-test101");
            Assert.Null(resl);

        }

        [Fact]
        public async Task SetAssociation()
        {
            AssociationRequest associationRequest = new AssociationRequest()
            {
                IsEligible = true,
                ProfileNumber = "100"
            };
            var res = new HoursCollectionService(_engagementService);
            var resl = await res.SetAssociation(associationRequest);
            Assert.Null(resl);

        }

        [Fact]
        public async Task UpdateTopStatus()
        {
            UpdateProfileStatusRequest profileStatusRequest = new UpdateProfileStatusRequest()
            {
                ProfileNumber = "100",
                StatusGlobalId = "10",
            };
            var res = new HoursCollectionService(_engagementService);
            var resl = await res.UpdateTopStatus(profileStatusRequest);
            Assert.Null(resl);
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
                ProfileTeamMembers = new List<ProfileTeamResponse>(){
                    new ProfileTeamResponse()
                    {
                         Email="test@deloitte.com",
                         FirstName="AuditTest",
                         LastName="test",
                         GlobalPersonId=100,
                         PreferredFullName="Audit test",
                         RoleGlobalId=1
                    }
                }
            };
            var res = new HoursCollectionService(_engagementService);
            var resl = await res.UpdateProfileInfo(profileInformation);
            Assert.Null(resl);

        }

    }
}
