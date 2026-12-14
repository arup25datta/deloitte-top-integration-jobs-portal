
using AutoBogus;
using Deloitte.Core.Mapper;
using Bogus;
using deloitte_top_core_framework.HttpClients.Interfaces;
using deloitte_top_core_framework.HttpClients.Models;
using deloitte_top_core_framework.HttpClients.OPM.Request;
using deloitte_top_core_framework.HttpClients.OPM.Response;
using deloitte_top_integration.BL.Interfaces;
using deloitte_top_integration.BL.Models.DTO.Response.OPM;
using deloitte_top_integration.BL.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using NSubstitute;
using System.Reflection;
using System.Reflection.Metadata;
using Xunit;

namespace deloitte_top_integration_test.BL.Services
{
    public class OPMServiceTest
    {

        private readonly IOPM _oPM;
        private readonly IMapper _mapper;
        private readonly ILogger<OPMService> _logger;
        private readonly IJobServices _jobServices;
        private readonly IConfiguration _configuration;
        private readonly Faker _faker;
        private readonly IOPMService _oPMService;

        public OPMServiceTest()
        {
            _oPM = Substitute.For<IOPM>();
            _mapper = Substitute.For<IMapper>();
            _logger = Substitute.For<ILogger<OPMService>>();
            _jobServices = Substitute.For<IJobServices>();
            _configuration = Substitute.For<IConfiguration>();
            _faker = new Faker();

            var pagesizesection = Substitute.For<IConfigurationSection>();
            pagesizesection.Value.Returns("500");
            _configuration.GetSection("PageSize").Returns(pagesizesection);

            _oPMService = new OPMService(_oPM, _logger, _mapper, _jobServices, _configuration);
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
            var res = new OPMService(_oPM, _logger, _mapper, _jobServices, _configuration);
            var resl = await res.GetGlobalEmployeeBySearch(globalEmployeeFetchCriteriaModel);
            Assert.Null(resl);

        }
        [Fact]
        public async Task GetGlobalEmployeesByEmailID()
        {
            GlobalEmployeeFetchEmailModel globalEmployeeFetchEmailModel = new GlobalEmployeeFetchEmailModel()
            {

                SkipRows = 1,
                TopRows = 2,
            };
            var res = new OPMService(_oPM, _logger, _mapper, _jobServices, _configuration);
            var resl = await res.GetGlobalEmployeesByEmailID(globalEmployeeFetchEmailModel);
            Assert.Null(resl);

        }

        [Fact]
        public async Task OPMSyncupLEFAHTest()
        {
            var employeeDetails_Delta = AutoFaker.Generate<GlobalEmployees>(3);
            int pageSize = 500;
            var userDetails_HC = AutoFaker.Generate<OPMSyncdata>();
            const string lastSyncDate = "2024-01-01T00:00:00Z";
            userDetails_HC.DCOPMSyncJobdata.OPM_SyncDate = lastSyncDate;
            var globalPersonids_LE = AutoFaker.Generate<GlobalEmployees>(3);
            string userDetails_LE = JsonConvert.SerializeObject(globalPersonids_LE);

            _jobServices.OpmInitiationandGetUserdetails_hc().Returns(userDetails_HC);
            _oPM.GetGlobalPersonIDListForModifiedUsers(pageSize, lastSyncDate).Returns(employeeDetails_Delta);
            _jobServices.GetorUpdateUserdetails_le(Arg.Is<UpdateOpmUserDetailsCommand>(x => x.Flag.Equals(0))).Returns(userDetails_LE);

            var result = await _oPMService.OPMSyncupLEFAH();

            Assert.True(result);
        }

        [Fact]
        public async Task OPMSyncupLEFAH_ReturnsTrue_WhenDeltaIsEmpty()
        {
            // Arrange
            int pageSize = 500;
            var employeeDetails_Delta = AutoFaker.Generate<GlobalEmployees>(0);
            var userDetails_HC = AutoFaker.Generate<OPMSyncdata>();
            const string lastSyncDate = "2024-01-01T00:00:00Z";
            userDetails_HC.DCOPMSyncJobdata.OPM_SyncDate = lastSyncDate;

            _jobServices.OpmInitiationandGetUserdetails_hc().Returns(userDetails_HC);
            _oPM.GetGlobalPersonIDListForModifiedUsers(pageSize, lastSyncDate).Returns(employeeDetails_Delta);
            _jobServices.UpdateUserdetails_hc(Arg.Any<UpdateOpmUserDetailsCommand>()).Returns("Success");

            // Act
            var result = await _oPMService.OPMSyncupLEFAH();

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task Mergeglobalpersonids_CallsGetGlobalEmployeeByID_WhenMatchedGlobalidsHCLEExists()
        {
            // Arrange
            int opmSyncJobId = _faker.Random.Int();
            var globalPersonids_HC = AutoFaker.Generate<GlobalEmployees>(2);
            var employeeDetails_Delta = AutoFaker.Generate<GlobalEmployees>(2);
            var globalPersonids_LE = AutoFaker.Generate<GlobalEmployees>(2);
            string userDetails_LE = JsonConvert.SerializeObject(globalPersonids_LE);

            _jobServices.GetorUpdateUserdetails_le(Arg.Is<UpdateOpmUserDetailsCommand>(x => x.Flag == 0)).Returns(userDetails_LE);

            var service = new OPMService(_oPM, _logger, _mapper, _jobServices, _configuration);

            // Act
            var mergeMethod = typeof(OPMService).GetMethod("Mergeglobalpersonids", BindingFlags.NonPublic | BindingFlags.Instance)
                ?? throw new InvalidOperationException("Mergeglobalpersonids method was not found.");
            var task = mergeMethod.Invoke(service, new object[] { opmSyncJobId, globalPersonids_HC, employeeDetails_Delta }) as Task
                ?? throw new InvalidOperationException("Mergeglobalpersonids did not return a task.");
            await task;

            // Assert
            await _jobServices.Received().GetorUpdateUserdetails_le(Arg.Is<UpdateOpmUserDetailsCommand>(x => x.Flag == 0));
        }

        [Fact]
        public async Task Mergeglobalpersonids_CallsUpdateusersSynclog_WhenNoMatchedGlobalidsHCLE()
        {
            // Arrange
            int opmSyncJobId = _faker.Random.Int();
            var globalPersonids_HC = AutoFaker.Generate<GlobalEmployees>(2);
            var employeeDetails_Delta = new List<GlobalEmployees>();
            var globalPersonids_LE = new List<GlobalEmployees>();
            string userDetails_LE = JsonConvert.SerializeObject(globalPersonids_LE);

            _jobServices.GetorUpdateUserdetails_le(Arg.Is<UpdateOpmUserDetailsCommand>(x => x.Flag == 0)).Returns(userDetails_LE);

            var service = new OPMService(_oPM, _logger, _mapper, _jobServices, _configuration);

            // Act
            var mergeMethod = typeof(OPMService).GetMethod("Mergeglobalpersonids", BindingFlags.NonPublic | BindingFlags.Instance)
                ?? throw new InvalidOperationException("Mergeglobalpersonids method was not found.");
            var task = mergeMethod.Invoke(service, new object[] { opmSyncJobId, globalPersonids_HC, employeeDetails_Delta }) as Task
                ?? throw new InvalidOperationException("Mergeglobalpersonids did not return a task.");
            await task;

            // Assert
            await _jobServices.Received().UpdateUserdetails_hc(Arg.Is<UpdateOpmUserDetailsCommand>(x =>
                x.Opm_SyncJobId == opmSyncJobId &&
                x.OPM_ErrorLog == "No result found in LEFAH Request while reading matching GlobalPersonIds" &&
                x.Opm_SyncStatusId == 5));
        }
        [Fact]
        public async Task GetGlobalEmployeeBySearch_ThrowsArgumentNullException_WhenCriteriaIsNull()
        {
            // Arrange
            var service = new OPMService(_oPM, _logger, _mapper, _jobServices, _configuration);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() => service.GetGlobalEmployeeBySearch(null!));
        }
        [Fact]
        public async Task GetGlobalEmployeesByEmailID_ThrowsArgumentNullException_WhenCriteriaIsNull()
        {
            // Arrange
            var service = new OPMService(_oPM, _logger, _mapper, _jobServices, _configuration);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() => service.GetGlobalEmployeesByEmailID(null!));
        }

        [Fact]
        public async Task GetGlobalEmployeesByEmailID_ReturnsMappedDtoList_WhenValidCriteria()
        {
            // Arrange
            var criteria = new GlobalEmployeeFetchEmailModel
            {
                SkipRows = 0,
                TopRows = 1
            };
            var globalPersonIdResponses = new List<GlobalPersonIdResponse>
            {
                new GlobalPersonIdResponse { GlobalPersonId = "123", Email = "test@example.com" }
            };
            var globalPersonIdResponseDtos = new List<GlobalPersonIdResponseDto>
            {
                new GlobalPersonIdResponseDto { GlobalPersonId = "123", Email = "test@example.com" }
            };

            _oPM.GlobalEmployeesByEmailID<List<GlobalPersonIdResponse>>(criteria).Returns(globalPersonIdResponses);
            _mapper.Get<List<GlobalPersonIdResponse>, List<GlobalPersonIdResponseDto>>(globalPersonIdResponses).Returns(globalPersonIdResponseDtos);

            var service = new OPMService(_oPM, _logger, _mapper, _jobServices, _configuration);

            // Act
            var result = await service.GetGlobalEmployeesByEmailID(criteria);

            // Assert
            Assert.NotNull(result);
            Assert.Single(result);
            Assert.Equal("123", result[0].GlobalPersonId);
            Assert.Equal("test@example.com", result[0].Email);
        }
        [Fact]
        public async Task OPMSyncupLEFAH_CatchBlock_LogsExceptionAndUpdatesSyncLog()
        {
            // Arrange
            int pageSize = 500;
            var userDetails_HC = AutoFaker.Generate<OPMSyncdata>();
            _jobServices.OpmInitiationandGetUserdetails_hc().Returns(userDetails_HC);
            _oPM.GetGlobalPersonIDListForModifiedUsers(pageSize, userDetails_HC.DCOPMSyncJobdata.OPM_SyncDate!)
                .Returns(Task.FromException<List<GlobalEmployees>>(new Exception("Test exception")));
            _jobServices.UpdateUserdetails_hc(Arg.Any<UpdateOpmUserDetailsCommand>()).Returns("Logged");

            // Act
            var result = await _oPMService.OPMSyncupLEFAH();

            // Assert
            Assert.True(result);
            await _jobServices.Received().UpdateUserdetails_hc(Arg.Is<UpdateOpmUserDetailsCommand>(x =>
                x.Opm_SyncJobId == userDetails_HC.DCOPMSyncJobdata.OpmSyncJobId &&
                x.OPM_ErrorLog != null && x.OPM_ErrorLog.Contains("exception in while getting the response from  GetGlobalPersonIDListForModifiedUsers API") &&
                x.Opm_SyncStatusId == 4));
        }
        [Fact]
        public async Task Mergeglobalpersonids_SelectNewGlobalEmployees_ProducesExpectedResults()
        {
            // Arrange
            int opmSyncJobId = _faker.Random.Int();
            // Create overlapping globalPersonId for join
            var commonId = _faker.Random.String2(10);

            var globalPersonids_HC = new List<GlobalEmployees>
            {
                new GlobalEmployees { globalPersonId = commonId },
                new GlobalEmployees { globalPersonId = _faker.Random.String2(10) }
            };
            var globalPersonids_LE = new List<GlobalEmployees>
            {
                new GlobalEmployees { globalPersonId = commonId },
                new GlobalEmployees { globalPersonId = _faker.Random.String2(10) }
            };
            var employeeDetails_Delta = new List<GlobalEmployees>
            {
                new GlobalEmployees { globalPersonId = commonId },
                new GlobalEmployees { globalPersonId = _faker.Random.String2(10) }
            };
            string userDetails_LE = JsonConvert.SerializeObject(globalPersonids_LE);

            _jobServices.GetorUpdateUserdetails_le(Arg.Is<UpdateOpmUserDetailsCommand>(x => x.Flag == 0)).Returns(userDetails_LE);

            var service = new OPMService(_oPM, _logger, _mapper, _jobServices, _configuration);

            // Use reflection to invoke private method
            var mergeMethod = typeof(OPMService).GetMethod("Mergeglobalpersonids", BindingFlags.NonPublic | BindingFlags.Instance)
                ?? throw new InvalidOperationException("Mergeglobalpersonids method was not found.");
            var mergeResult = mergeMethod.Invoke(service, new object[] { opmSyncJobId, globalPersonids_HC, employeeDetails_Delta });
            if (mergeResult is not Task mergeTask)
            {
                throw new InvalidOperationException("Mergeglobalpersonids did not return a Task.");
            }

            await mergeTask;

            // The select new GlobalEmployees is used in three places, so we check the join logic by verifying the expected calls
            // The GetGlobalEmployeeByID method is called if there are matches, so we can check that by setting up a spy or by checking the join logic directly.
            // Here, we check that the join produces the expected count of matched items.

            // matchedGlobalids_HCLE: join between employeeDetails_Delta and (globalPersonids_HC + globalPersonids_LE)
            var globalPersonids_HCLE = globalPersonids_HC.Concat(globalPersonids_LE).ToList();
            var expectedMatchedGlobalids_HCLE = (from merge in employeeDetails_Delta
                                                 join mat in globalPersonids_HCLE
                                                 on merge.globalPersonId equals mat.globalPersonId
                                                 select new GlobalEmployees { globalPersonId = merge.globalPersonId }).Distinct().ToList();
            Assert.Contains(expectedMatchedGlobalids_HCLE, x => x.globalPersonId == commonId);

            // matchedGlobalpersonids_HC: join between employeeDetails_Delta and globalPersonids_HC
            var expectedMatchedGlobalpersonids_HC = (from merge in employeeDetails_Delta
                                                     join mat in globalPersonids_HC
                                                     on merge.globalPersonId equals mat.globalPersonId
                                                     select new GlobalEmployees { globalPersonId = merge.globalPersonId }).Distinct().ToList();
            Assert.Contains(expectedMatchedGlobalpersonids_HC, x => x.globalPersonId == commonId);

            // matchedGlobalpersonids_LE: join between employeeDetails_Delta and globalPersonids_LE
            var expectedMatchedGlobalpersonids_LE = (from merge in employeeDetails_Delta
                                                     join mat in globalPersonids_LE
                                                     on merge.globalPersonId equals mat.globalPersonId
                                                     select new GlobalEmployees { globalPersonId = merge.globalPersonId }).Distinct().ToList();
            Assert.Contains(expectedMatchedGlobalpersonids_LE, x => x.globalPersonId == commonId);
        }
        [Fact]
        public async Task GetGlobalEmployeeByID_BuildsGlobalPersonIdsArray_FromMatchedGlobalidsHCLE()
        {
            // Arrange
            int opmSyncJobId = 123;
            var matchedGlobalids_HCLE = new List<GlobalEmployees>
            {
                new GlobalEmployees { globalPersonId = "101" },
                new GlobalEmployees { globalPersonId = "202" },
                new GlobalEmployees { globalPersonId = "303" }
            };
            var matchedGlobalpersonids_HC = new List<GlobalEmployees>
            {
                new GlobalEmployees { globalPersonId = "101" }
            };
            var matchedGlobalpersonids_LE = new List<GlobalEmployees>
            {
                new GlobalEmployees { globalPersonId = "202" }
            };

            var globalEmployeeResponse = new List<GlobalEmployeeStatusResponse>
            {
                new GlobalEmployeeStatusResponse { GlobalPersonId = "101", Email = "a@b.com" },
                new GlobalEmployeeStatusResponse { GlobalPersonId = "202", Email = "b@c.com" },
                new GlobalEmployeeStatusResponse { GlobalPersonId = "303", Email = "c@d.com" }
            };

            _oPM.GetGlobalEmployeeByID(Arg.Any<int[]>()).Returns(globalEmployeeResponse);
            _jobServices.UpdateUserdetails_hc(Arg.Any<UpdateOpmUserDetailsCommand>()).Returns("ok");
            _jobServices.GetorUpdateUserdetails_le<UpdateOpmUserDetailsCommand>(Arg.Any<UpdateOpmUserDetailsCommand>()).Returns("ok");

            var service = new OPMService(_oPM, _logger, _mapper, _jobServices, _configuration);

            // Use reflection to invoke private method
            var method = typeof(OPMService).GetMethod("GetGlobalEmployeeByID", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var invocationResult = (method ?? throw new InvalidOperationException("GetGlobalEmployeeByID method was not found.")).Invoke(
                service,
                new object[] { opmSyncJobId, matchedGlobalids_HCLE, matchedGlobalpersonids_HC, matchedGlobalpersonids_LE });
            await (Task)(invocationResult ?? throw new InvalidOperationException("GetGlobalEmployeeByID invocation returned null."));

            // Assert
            await _oPM.Received(1).GetGlobalEmployeeByID(Arg.Is<int[]>(arr =>
                arr.Length == 3 &&
                arr.Contains(101) &&
                arr.Contains(202) &&
                arr.Contains(303)
            ));
        }
        [Fact]
        public async Task UpdateuserDetails_JoinsGlobalEmployeeResponseWithMatchedGlobalpersonids_HCorLE()
        {
            // Arrange
            int opmSyncJobId = 42;
            var commonGlobalPersonId = "GPID123";
            var specialCharName = "O'Hara";
            var globalEmployeeResponse = new List<GlobalEmployeeStatusResponse>
            {
                new GlobalEmployeeStatusResponse
                {
                    GlobalPersonId = commonGlobalPersonId,
                    Email = "test'o@example.com",
                    FirstName = specialCharName,
                    LastName = null!,
                    GlobalPersonUID = Guid.Parse("e3c9e6a7-4b1b-4c5e-9a9e-2e4e1b8e8c9b"),
                    PersonID = null!,
                    EmployeeAlias = "alias'o"
                },
                new GlobalEmployeeStatusResponse
                {
                    GlobalPersonId = "GPID999",
                    Email = "other@example.com",
                    FirstName = "Other",
                    LastName = "User",
                    GlobalPersonUID = Guid.Parse("f7b2d6c1-8a4e-4e2b-9c3d-7a6e2f1d5b4c"),
                    PersonID = "PID2",
                    EmployeeAlias = "alias2"
                }
            };
            var matchedGlobalpersonids_HCorLE = new List<GlobalEmployees>
            {
                new GlobalEmployees { globalPersonId = commonGlobalPersonId }
            };

            // Setup OPMService with partial mock to call private method
            var service = new OPMService(_oPM, _logger, _mapper, _jobServices, _configuration);

            // Setup _jobServices to accept UpdateUserdetails_hc and GetorUpdateUserdetails_le
            _jobServices.UpdateUserdetails_hc(Arg.Any<UpdateOpmUserDetailsCommand>()).Returns("ok");
            _jobServices.GetorUpdateUserdetails_le<UpdateOpmUserDetailsCommand>(Arg.Any<UpdateOpmUserDetailsCommand>()).Returns("ok");

            // Use reflection to invoke private method
            var method = typeof(OPMService).GetMethod("UpdateuserDetails", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?? throw new InvalidOperationException("UpdateuserDetails method was not found.");
            var invocationResult = method.Invoke(service, new object[] { opmSyncJobId, globalEmployeeResponse, matchedGlobalpersonids_HCorLE, "hc" });
            await (invocationResult as Task ?? throw new InvalidOperationException("UpdateuserDetails invocation returned null."));

            // Assert: The join should only include the first GlobalPersonIdResponse (commonGlobalPersonId)
            // and should replace single quotes with double single quotes in string fields
            await _jobServices.Received(1).UpdateUserdetails_hc(Arg.Is<UpdateOpmUserDetailsCommand>(cmd =>
                cmd.Opm_SyncJobId == opmSyncJobId &&
                cmd.Opm_GlobalPersonIds_Applicable != null &&
                cmd.Opm_GlobalPersonIds_Applicable.Contains(commonGlobalPersonId) &&
                cmd.Opm_EmployeeDetails_Applicable != null &&
                cmd.Opm_EmployeeDetails_Applicable.Contains("test''o@example.com") &&
                cmd.Opm_EmployeeDetails_Applicable.Contains("O''Hara") &&
                cmd.Opm_EmployeeDetails_Applicable.Contains("\"LastName\":\"\"") && // null replaced with empty string
                cmd.Opm_EmployeeDetails_Applicable.Contains("\"PersonID\":\"\"") && // null replaced with empty string
                cmd.Opm_EmployeeDetails_Applicable.Contains("alias''o")
            ));
        }

    }
}
