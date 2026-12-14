using Deloitte.Core.Mapper;
using deloitte_top_core_framework.HttpClients.Interfaces;
using deloitte_top_core_framework.HttpClients.Models.FormAp.Requests;
using deloitte_top_integration.BL.Interfaces;
using deloitte_top_integration.BL.Services;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace deloitte_top_integration_test.BL.Services
{
    public class FormApIntegServiceTest
    {
        private readonly IFormApService _formApIntegService;
        private readonly IMapper _mapper;


        public FormApIntegServiceTest()
        {
            _formApIntegService = Substitute.For<IFormApService>();
            _mapper = Substitute.For<IMapper>();
        }

        [Fact]
        public async Task GetFormApInfoByFormApNumber()
        {
            var res = new FormApIntegService(_formApIntegService, _mapper);
            var resl = await res.GetFormApInfoByFormApNumber("MAT-US-AP-100-2023", "AuditTest1005@deloitte.com");
            Assert.Null(resl);
        }

        [Fact]
        public async Task GetFormApStatus()
        {
            var res = new FormApIntegService(_formApIntegService, _mapper);
            var resl = await res.GetFormApStatus("MAT-US-AP-100-2023");
            Assert.Null(resl);
        }

        [Fact]
        public async Task AssociateWithFormAp()
        {
            TopFormApAssociationRequest topFormApAssociation = new TopFormApAssociationRequest()
            {
                AssociatedTopNumber = "FAH-0100",
                IsAssociateTOP = true,
                ProfileNumber = "100"
            };
            var res = new FormApIntegService(_formApIntegService, _mapper);
            var resl = await res.AssociateWithFormAp(topFormApAssociation);
            Assert.Empty(resl);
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
            var res = new FormApIntegService(_formApIntegService, _mapper);
            var resl = await res.PushOafHoursSummary(topHoursSummary);
            Assert.Empty(resl);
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

            var res = new FormApIntegService(_formApIntegService, _mapper);
            var resl = await res.SyncLegalEntity(updateLegalEntity);
            Assert.Empty(resl);
        }
    }
}
