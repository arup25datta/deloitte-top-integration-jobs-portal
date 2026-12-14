using deloitte_top_core_framework.HttpClients.Models.V2.LegalEntityDetails.Request;
using deloitte_top_integration.BL.Interfaces.V2;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace deloitte_top_integration.Infrastructure.Controllers.V2
{
    [ApiController]
    [Authorize(Roles = "MATGlobalConsumers, TOPInternalConsumer")]
    [Route("/api/mat-aac/v2/[Controller]")]
    public class LegalEntityController : ControllerBase
    {
        private readonly ILegalEntityService _legalEntityService_V2;
        public LegalEntityController(ILegalEntityService legalEntityService_V2)
        {
            _legalEntityService_V2 = legalEntityService_V2;
        }

        [HttpPost]
        [Route("getlegalentitydetails")]
        public async Task<ActionResult> GetLegalEntityDetails([FromBody] LEDetailsRequest LegalEntityRequest)
        {
            var response = await _legalEntityService_V2.GetLegalEntityDetails(LegalEntityRequest);
            return Ok(response);
        }
    }
}
