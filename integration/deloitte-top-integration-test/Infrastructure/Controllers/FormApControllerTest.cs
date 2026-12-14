using deloitte_top_core_framework.HttpClients.Models.FormAp.Requests;
using deloitte_top_core_framework.HttpClients.Models.FormAp.Responses;
using deloitte_top_integration.BL.Interfaces;
using deloitte_top_integration.BL.Models.DTO.Response.FormAp;
using deloitte_top_integration.Infrastructure.Controllers;
using NSubstitute;
using Xunit;

namespace deloitte_top_integration_test.Infrastructure.Controllers
{
    public class FormApControllerTest
    {

        private readonly IFormApIntegService _formApIntegService;
        public FormApControllerTest()
        {
            _formApIntegService = Substitute.For<IFormApIntegService>();

        }

        [Fact]
        public async Task GetFormApInfoByFormApNumber()
        {
            FormApResponseDto response = new FormApResponseDto()
            {

                ClientName = "TestClient",
                CIK = "xyz12345",
                ProfileNumber = "100",
                CountryCode = "test123",
                ApprovalDuedate = "10/12/2023",
                //FirmName = "TestFirm",
                DeliverableReleaseDate = "10/12/2023",
                FiscalYearEnd = "2024",
                IsProfileEligible = true,
                IssuerName = "Audittest",
                ProfileTeamMembers = new List<ProfileTeamResponseDto>() {
                    new ProfileTeamResponseDto()
                    {
                        Email = "test@deloitte.com",
                        FirstName = "AuditTest",
                        LastName = "test",
                        GlobalPersonId = "100",
                        PreferredFullName = "Audit test",
                        RoleGlobalId = 1
                    }
                },
                Initiator = new InitiatorResponseDto()
                {
                    Email = "test@deloitte.com",
                    FirstName = "AuditTest",
                    LastName = "test",
                    GlobalPersonId = "100",
                    PreferredFullName = "Audit test",
                }
            };

            _formApIntegService.GetFormApInfoByFormApNumber("MAT-US-AP-100-2023", "AuditTest1005@deloitte.com").Returns(response);
            var mainresult = new FormApController(_formApIntegService);
            var result = await mainresult.GetFormApInfoByFormApNumber("MAT-US-AP-100-2023", "AuditTest1005@deloitte.com");
            Assert.NotNull(result);

        }

        [Fact]
        public async Task GetFormApStatusByProfileNumber()
        {
            FormApStatusResponse formApStatusResponse = new FormApStatusResponse()
            {
                IsTopAssociated = true,
                ProfileNumber = "100",
                StatusGlobalId = 100
            };
            _formApIntegService.GetFormApStatus("MAT-US-AP-100-2023").Returns(formApStatusResponse);
            var mainresult = new FormApController(_formApIntegService);
            var result = await mainresult.GetFormApStatusByProfileNumber("MAT-US-AP-100-2023");
            Assert.NotNull(result);
        }

        [Fact]
        public async Task AssociateWithFormAp()
        {
            TopFormApAssociationRequest topFormApAssociation = new TopFormApAssociationRequest()
            {
                AssociatedTopNumber = "100",
                ProfileNumber = "200",
                IsAssociateTOP = true
            };
            _formApIntegService.AssociateWithFormAp(topFormApAssociation).Returns("test");
            var mainresult = new FormApController(_formApIntegService);
            var result = await mainresult.AssociateWithFormAp(topFormApAssociation);
            Assert.NotNull(result);
        }

        [Fact]
        public async Task PushOafHoursSummary()
        {
            TopHoursSummary topHoursSummary = new TopHoursSummary()
            {
                OtherAccountingFirms = new List<TopLegalEntitySummaryDetails> {
                    new TopLegalEntitySummaryDetails()
                     {
                         City="Alabama",
                         CountryCode="US",
                          LegalEntityId=1,
                          LegalEntityName="testentity",
                          LeRegionDetail="testRegion",
                          OafHrs=20,
                          OafPercentage=100,
                          PcaobFirmId="1",
                          RangeCode="TT",
                          StateCode="AL"
                     }
                },
                ParticipantSummary = new TopLECountSummary()
                {
                    NoOfAccountingFirms = 2,
                    RangeCode = "TT"
                },
                ProfileNumber = "100"

            };

            _formApIntegService.PushOafHoursSummary(topHoursSummary).Returns("test");
            var mainresult = new FormApController(_formApIntegService);
            var result = await mainresult.PushOafHoursSummary(topHoursSummary);
            Assert.NotNull(result);
        }

        [Fact]
        public async Task SyncLegalEntity()
        {
            UpdateLegalEntityRequest updateLegalEntity = new UpdateLegalEntityRequest()
            {
                LegalEntityId = 1,
                City = "Alabama",
                CountryCode = "US",
                LegalEntityName = "testEntity",
                PcaobFirmId = "100",
                StateCode = "AL"
            };
            _formApIntegService.SyncLegalEntity(updateLegalEntity).Returns("test");
            var mainresult = new FormApController(_formApIntegService);
            var result = await mainresult.SyncLegalEntity(updateLegalEntity);
            Assert.NotNull(result);
        }
    }
}
