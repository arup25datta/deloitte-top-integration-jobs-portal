using deloitte_top_core_framework.HttpClients.OPM.Request;
using deloitte_top_core_framework.HttpClients.OPM.Response;
using deloitte_top_integration.BL.Interfaces;
using deloitte_top_integration.BL.Models.DTO.Response.OPM;
using deloitte_top_integration.Infrastructure.Controllers;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using Xunit;

namespace deloitte_top_integration_test.Infrastructure.Controllers
{
    public class OPMControllerTest
    {

        private readonly IOPMService _oPMService;
        public OPMControllerTest()
        {
            _oPMService = Substitute.For<IOPMService>();
        }
        [Fact]
        public async Task GetGlobalEmployeeBySearch()
        {
            GlobalEmployeeFetchCriteriaModel globalEmployeeFetchCriteriaModel = new GlobalEmployeeFetchCriteriaModel()
            {
                keyword = "xyz",
                Skip = 1,
                Top = 2,
            };
            List<GlobalPersonIdResponseDto> userViewResponses = new List<GlobalPersonIdResponseDto>()
            {
                new GlobalPersonIdResponseDto()
                {
                    CountryCode="101",
                    CountryDesc="Ascend",
                    FirstName="user",
                    LastName="@deloitte.com",
                    PreferredFullName="user@deloitte.com",
                    Email="usertest@deloitte.com",
                    EmployeeAlias="us01",
                    JobTitle="Auditor",
                    OfficeDesc="usa",
                    GlobalPersonId="12345"
                }
            };
            _oPMService.GetGlobalEmployeeBySearch(globalEmployeeFetchCriteriaModel).Returns(userViewResponses);
            var mainresult = new OPMController(_oPMService);
            var result = await mainresult.GetGlobalEmployeeBySearch(globalEmployeeFetchCriteriaModel);
            Assert.NotNull(result);
        }
        [Fact]
        public async Task GetGlobalEmployeesByEmailID()
        {
            GlobalEmployeeFetchEmailModel globalEmployeeFetchEmailModel = new GlobalEmployeeFetchEmailModel()
            {
                SkipRows = 1,
                TopRows = 2,
            };
            List<GlobalPersonIdResponseDto> userViewResponses = new List<GlobalPersonIdResponseDto>()
            {
                new GlobalPersonIdResponseDto()
                {
                    CountryCode="101",
                    CountryDesc="Ascend",
                    FirstName="user",
                    LastName="@deloitte.com",
                    PreferredFullName="user@deloitte.com",
                    Email="usertest@deloitte.com",
                    EmployeeAlias="us01",
                    JobTitle="Auditor",
                    OfficeDesc="usa"
                }
            };
            _oPMService.GetGlobalEmployeesByEmailID(globalEmployeeFetchEmailModel).Returns(userViewResponses);
            var mainresult = new OPMController(_oPMService);
            var result = await mainresult.GetGlobalEmployeesByEmailID(globalEmployeeFetchEmailModel);
            Assert.NotNull(result);

        }

        [Fact]
        public async Task OPMSyncupLEFAH_ReturnsOk_WhenServiceSucceeds()
        {
            _oPMService.OPMSyncupLEFAH().Returns(Task.FromResult(true));
            var controller = new OPMController(_oPMService);

            var result = await controller.OPMSyncupLEFAH();

            Assert.IsType<Microsoft.AspNetCore.Mvc.OkResult>(result);
        }

        [Fact]
        public async Task OPMSyncupLEFAH_ReturnsOk_WhenServiceThrowsException()
        {
            _oPMService.OPMSyncupLEFAH().Returns<Task<bool>>(x => { throw new Exception("sync error"); });
            var controller = new OPMController(_oPMService);

            var result = await controller.OPMSyncupLEFAH();

            Assert.IsType<Microsoft.AspNetCore.Mvc.OkResult>(result);
        }

        [Fact]
        public async Task GetGlobalEmployeeSearch_Exception()
        {
            GlobalEmployeeFetchCriteriaModel globalEmployeeFetchCriteriaModel = null!;
            List<GlobalPersonIdResponseDto> userViewResponses = null!;
            _oPMService.GetGlobalEmployeeBySearch(globalEmployeeFetchCriteriaModel).Returns(userViewResponses);
            var mainresult = new OPMController(_oPMService);
            var result = await mainresult.GetGlobalEmployeeBySearch(globalEmployeeFetchCriteriaModel);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task GetGlobalEmployeeByEmailId_Exception()
        {
            GlobalEmployeeFetchEmailModel globalEmployeeFetchEmailModel = null!;
            List<GlobalPersonIdResponseDto> userViewResponses = null!;
            _oPMService.GetGlobalEmployeesByEmailID(globalEmployeeFetchEmailModel).Returns(userViewResponses);
            var mainresult = new OPMController(_oPMService);
            var result = await mainresult.GetGlobalEmployeesByEmailID(globalEmployeeFetchEmailModel);

            Assert.IsType<BadRequestObjectResult>(result);
        }
    }
}
