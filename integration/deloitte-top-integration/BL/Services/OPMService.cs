using deloitte_top_integration.BL.Interfaces;
using deloitte_top_core_framework.HttpClients.Interfaces;
using deloitte_top_core_framework.HttpClients.OPM.Response;
using deloitte_top_core_framework.HttpClients.OPM.Request;
using Deloitte.Core.Mapper;
using deloitte_top_integration.BL.Models.DTO.Response.OPM;
using deloitte_top_core_framework.HttpClients.Models;
using Newtonsoft.Json;

namespace deloitte_top_integration.BL.Services
{
    public class OPMService : IOPMService
    {
        private readonly IOPM _oPM;
        private readonly IMapper _mapper;
        private readonly ILogger<OPMService> _logger;
        private readonly IJobServices _jobServices;
        private readonly IConfiguration _configuration;
        public OPMService(IOPM oPM, ILogger<OPMService> logger, IMapper mapper, IJobServices jobServices, IConfiguration configuration)
        {
            _oPM = oPM;
            _logger = logger;
            _mapper = mapper;
            _jobServices = jobServices;
            _configuration = configuration;
        }

        public async Task<List<GlobalPersonIdResponseDto>> GetGlobalEmployeeBySearch(GlobalEmployeeFetchCriteriaModel criteria)
        {
            _logger.LogInformation("GetGlobalEmployeeBySearch initiated via integration");
            _ = criteria ?? throw new ArgumentNullException(nameof(criteria));

            List<GlobalPersonIdResponse> users = null!;
            users = await _oPM.GlobalEmployeesBySearch(criteria);
            var usersDto = _mapper.Get<List<GlobalPersonIdResponse>, List<GlobalPersonIdResponseDto>>(users);
            return usersDto;
        }

        public async Task<List<GlobalPersonIdResponseDto>> GetGlobalEmployeesByEmailID(GlobalEmployeeFetchEmailModel criteria)
        {
            _logger.LogInformation("GetGlobalEmployeesByEmailID initiated via integration");
            _ = criteria ?? throw new ArgumentNullException(nameof(criteria));

            List<GlobalPersonIdResponse> users = null!;
            users = await _oPM.GlobalEmployeesByEmailID<List<GlobalPersonIdResponse>>(criteria);
            var usersDto = _mapper.Get<List<GlobalPersonIdResponse>, List<GlobalPersonIdResponseDto>>(users);

            return usersDto;
        }
        public async Task<bool> OPMSyncupLEFAH()
        {
            int opmSyncJobId = 0;
            try
            {
                _logger.LogInformation("OPMSyncupLEFAH Started from Integratrion");
                int pageSize = _configuration.GetValue<int>("PageSize");
                OPMSyncdata userDetails_HC = await _jobServices.OpmInitiationandGetUserdetails_hc();
                if (userDetails_HC == null) return true;
                opmSyncJobId = userDetails_HC.DCOPMSyncJobdata?.OpmSyncJobId ?? 0;
                List<GlobalEmployees> globalPersonids_HC = userDetails_HC.GlobalPersonIddata ?? new List<GlobalEmployees>();

                List<GlobalEmployees> employeeDetails_Delta = await _oPM.GetGlobalPersonIDListForModifiedUsers(pageSize, userDetails_HC.DCOPMSyncJobdata?.OPM_SyncDate ?? string.Empty) ?? new List<GlobalEmployees>();
                _logger.LogInformation("Successfully got the response from delta API. Count: {Count}", employeeDetails_Delta.Count);
                employeeDetails_Delta = employeeDetails_Delta.DistinctBy(o => o.globalPersonId).ToList();


                if (employeeDetails_Delta.Count > 0)
                {
                    await Mergeglobalpersonids(opmSyncJobId, globalPersonids_HC, employeeDetails_Delta);
                }
                else
                {
                    await UpdateusersSynclog(opmSyncJobId, "No result found in OPM Request while reading GlobalEmployeesByUpdateDate API", 3);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception while getting the response from GetGlobalPersonIDListForModifiedUsers API");
                await UpdateusersSynclog(opmSyncJobId, " exception in while getting the response from  GetGlobalPersonIDListForModifiedUsers API", 4);
            }
            return true;
        }

        private async Task Mergeglobalpersonids(int opmSyncJobId, List<GlobalEmployees> globalPersonids_HC, List<GlobalEmployees> employeeDetails_Delta)
        {
            UpdateOpmUserDetailsCommand opmSync = new UpdateOpmUserDetailsCommand { Flag = 0 };
            var userDetails_LE = await _jobServices.GetorUpdateUserdetails_le<UpdateOpmUserDetailsCommand>(opmSync);
            List<GlobalEmployees> globalPersonids_LE = (!string.IsNullOrEmpty(userDetails_LE)
                ? JsonConvert.DeserializeObject<List<GlobalEmployees>>(userDetails_LE)
                : null) ?? new List<GlobalEmployees>();
            var globalPersonids_HCLE = globalPersonids_HC.Concat(globalPersonids_LE).ToList();




            List<GlobalEmployees> matchedGlobalids_HCLE = (from merge in employeeDetails_Delta
                                                           join mat in globalPersonids_HCLE
                                                                on merge.globalPersonId equals mat.globalPersonId
                                                           select new GlobalEmployees
                                                           {
                                                               globalPersonId =
                                                               merge.globalPersonId
                                                           }).Distinct().ToList();

            List<GlobalEmployees> matchedGlobalpersonids_HC = (from merge in employeeDetails_Delta
                                                               join mat in globalPersonids_HC
                                                                    on merge.globalPersonId equals mat.globalPersonId
                                                               select new GlobalEmployees
                                                               {
                                                                   globalPersonId = merge.globalPersonId
                                                               }).Distinct().ToList();


            List<GlobalEmployees> matchedGlobalpersonids_LE = (from merge in employeeDetails_Delta
                                                               join mat in globalPersonids_LE
                                                                    on merge.globalPersonId equals mat.globalPersonId
                                                               select new GlobalEmployees
                                                               {
                                                                   globalPersonId = merge.globalPersonId
                                                               }).Distinct().ToList();

            if (matchedGlobalids_HCLE.Count > 0)
            {
                await GetGlobalEmployeeByID(opmSyncJobId, matchedGlobalids_HCLE, matchedGlobalpersonids_HC, matchedGlobalpersonids_LE);
            }
            else
            {
                await UpdateusersSynclog(opmSyncJobId, "No result found in LEFAH Request while reading matching GlobalPersonIds", 5);
            }
        }

        private async Task GetGlobalEmployeeByID(int opmSyncJobId, List<GlobalEmployees> matchedGlobalids_HCLE, List<GlobalEmployees> matchedGlobalpersonids_HC, List<GlobalEmployees> matchedGlobalpersonids_LE)
        {

            try
            {
                int[] globalPersonIds = matchedGlobalids_HCLE.Select(x => Convert.ToInt32(x.globalPersonId)).ToArray();
                List<GlobalEmployeeStatusResponse> globalEmployeeResponse = await _oPM.GetGlobalEmployeeByID(globalPersonIds) ?? new List<GlobalEmployeeStatusResponse>();

                if (globalEmployeeResponse.Count > 0)
                {
                    if (matchedGlobalpersonids_HC.Count > 0)
                    {
                        await UpdateuserDetails(opmSyncJobId, globalEmployeeResponse, matchedGlobalpersonids_HC, "hc");
                    }
                    if (matchedGlobalpersonids_LE.Count > 0)
                    {
                        await UpdateuserDetails(opmSyncJobId, globalEmployeeResponse, matchedGlobalpersonids_LE, "le");
                    }
                }
                else
                {
                    await UpdateusersSynclog(opmSyncJobId, "No result found in GetGlobalEmployeeByID API with matching GlobalPersonIds", 6);
                }
            }
            catch (Exception ex)
            {
                _logger.LogInformation(ex, "Exception Http client Request timeout of 100 seconds or task was cancelled while calling the GetGlobalEmployeeByID MAT API with matching GlobalPersonIds");
                await UpdateusersSynclog(opmSyncJobId, "Exception Http client Request timeout of 100 seconds or task was cancelled while calling the GetGlobalEmployeeByID MAT API with matching GlobalPersonIds", 6);
            }
        }

        private async Task UpdateuserDetails(int opmSyncJobId, List<GlobalEmployeeStatusResponse> globalEmployeeResponse, List<GlobalEmployees> matchedGlobalpersonids_HCorLE, string type)
        {
            #region hcle_employeedetails


            List<GlobalEmployeeStatusResponse> employeeDetails = (from userslist in globalEmployeeResponse
                                                                  join hcobj in matchedGlobalpersonids_HCorLE
                                                                            on userslist.GlobalPersonId equals hcobj.globalPersonId
                                                                  select new GlobalEmployeeStatusResponse
                                                                  {
                                                                      Email = userslist.Email == null ? "" : userslist.Email.Replace("'", "''"),
                                                                      FirstName = userslist.FirstName == null ? "" : userslist.FirstName.Replace("'", "''"),
                                                                      LastName = userslist.LastName == null ? "" : userslist.LastName.Replace("'", "''"),
                                                                      GlobalPersonUID = userslist.GlobalPersonUID,
                                                                      GlobalPersonId = userslist.GlobalPersonId == null ? "" : userslist.GlobalPersonId.Replace("'", "''"),
                                                                      PersonID = userslist.PersonID == null ? "" : userslist.PersonID.Replace("'", "''"),
                                                                      EmployeeAlias = userslist.EmployeeAlias == null ? "" : userslist.EmployeeAlias.Replace("'", "''"),
                                                                      EmployeeStatusCode = userslist.EmployeeStatusCode
                                                                  }).ToList();

            #endregion

            var matchedGlobalpersonidsjson_HCLE = JsonConvert.SerializeObject(matchedGlobalpersonids_HCorLE);
            int matchedGlobalpersonidscount_HCLE = matchedGlobalpersonids_HCorLE.Count;
            var employeeDetailsjson_HCLE = JsonConvert.SerializeObject(employeeDetails);
            int employeeDetailsjsoncount_HCLE = employeeDetails.Count;

            UpdateOpmUserDetailsCommand query = new UpdateOpmUserDetailsCommand()
            {
                Flag = 1,
                Opm_SyncJobId = opmSyncJobId,
                OPM_ErrorLog = "OPM Employee Sync Completed without error",
                OPM_JobLog = "",
                Opm_SyncStatusId = 3,
                Opm_GlobalPersonIds_Applicable = matchedGlobalpersonidsjson_HCLE,
                Opm_GlobalPersonIds_Applicable_Count = matchedGlobalpersonidscount_HCLE,
                Opm_EmployeeDetails_Applicable = employeeDetailsjson_HCLE,
                Opm_EmployeeDetails_Applicable_Count = employeeDetailsjsoncount_HCLE,
            };

            var data = type == "hc" ? await _jobServices.UpdateUserdetails_hc(query) : await _jobServices.GetorUpdateUserdetails_le<UpdateOpmUserDetailsCommand>(query);
        }

        private async Task UpdateusersSynclog(int opmSyncJobId, string opmErrorLog, int opmSyncStatusId)
        {
            UpdateOpmUserDetailsCommand query = new UpdateOpmUserDetailsCommand()
            {
                Opm_SyncJobId = opmSyncJobId,
                OPM_ErrorLog = opmErrorLog,
                Opm_SyncStatusId = opmSyncStatusId
            };
            var res = await _jobServices.UpdateUserdetails_hc(query);
        }


    }
}
