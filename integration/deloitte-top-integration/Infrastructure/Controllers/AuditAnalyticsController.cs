using deloitte_top_core_framework.Identity.Azure;
using deloitte_top_integration.BL.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace deloitte_top_integration.Infrastructure.Controllers
{
    [AzureAuthorize]
    [ApiController]
    [Route("api/v1/[Controller]")]
    public class AuditAnalyticsController : ControllerBase
    {
        private readonly IAuditAnalyticsService _aaService;

        public AuditAnalyticsController(
            IAuditAnalyticsService aaService)
        {
            _aaService = aaService;
        }

        [HttpGet]
        [Route("GetAuditAnalytics")]
        public async Task<IActionResult> GetAuditAnalytics(string searchText, int pageSize, int pageNumber)
        {

            var result = await _aaService.GetAuditAnalytics(searchText, pageSize, pageNumber);
            return Ok(result);
        }

    }
}
