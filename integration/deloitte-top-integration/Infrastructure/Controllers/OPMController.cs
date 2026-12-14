using deloitte_top_core_framework.HttpClients.Constants;
using deloitte_top_core_framework.HttpClients.OPM.Request;
using deloitte_top_core_framework.Identity.Azure;
using deloitte_top_integration.BL.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace deloitte_top_integration.Infrastructure.Controllers
{
    [AzureAuthorize]
    [ApiController]
    [Route("api/v1/[Controller]")]
    public class OPMController : ControllerBase
    {
        private readonly IOPMService _opmService;

        public OPMController(IOPMService opmService)
        {
            _opmService = opmService;

        }

        [HttpPost]
        [Route("GetGlobalEmployeeBySearch")]
        public async Task<ActionResult> GetGlobalEmployeeBySearch(GlobalEmployeeFetchCriteriaModel criteria)
        {
            try
            {
                criteria.Top = Constants.OpmPageSize;
                var result = await _opmService.GetGlobalEmployeeBySearch(criteria);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }

        [HttpPost]
        [Route("GetGlobalUserListByEmailID")]
        public async Task<ActionResult> GetGlobalEmployeesByEmailID(GlobalEmployeeFetchEmailModel criteria)
        {
            try
            {
                criteria.TopRows = Constants.OpmPageSize;
                var result = await _opmService.GetGlobalEmployeesByEmailID(criteria);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet]
        [Route("OPMSyncupLEFAH")]
        public async Task<ActionResult> OPMSyncupLEFAH()
        {
            _ = Task.Run(async () =>
            {
                try
                {
                    await _opmService.OPMSyncupLEFAH();
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                }
            });
            return Ok();
        }
    }
}
