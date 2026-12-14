using deloitte_top_core_framework.HttpClients.Models.LegalEntityDetails.Request;
using deloitte_top_integration.BL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace deloitte_top_integration.Infrastructure.Controllers
{
    [ApiController]
    [Authorize(Roles = "MATGlobalConsumers, TOPInternalConsumer")]
    [Route("/api/mat-aac/v1/[Controller]")]
    public class LegalEntityController : ControllerBase
    {
        private readonly ILegalEntityService _legalEntityService;
        public LegalEntityController(ILegalEntityService legalEntityService)
        {
            _legalEntityService = legalEntityService;
        }

        [HttpPost]
        [Route("getlegalentitydetails")]
        public async Task<ActionResult> GetLegalEntityDetails([FromBody] LegalEntityDetailsRequest LegalEntityRequest)
        {
            var response = await _legalEntityService.GetLegalEntityDetails(LegalEntityRequest);
            return Ok(response);
        }

        [HttpGet]
        [Route("Changes")]
        public async Task<ActionResult> GetLegalEntitychanges(DateTime updatedDate, int pageSize, int pageNumber)
        {
            var response = await _legalEntityService.GetLegalEntityDetailsbyModifiedDate(updatedDate, pageSize, pageNumber);
            return Ok(response);
        }
    }
}
