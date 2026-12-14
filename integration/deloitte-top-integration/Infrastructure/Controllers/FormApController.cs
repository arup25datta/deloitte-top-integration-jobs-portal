using deloitte_top_integration.BL.Interfaces;
using Microsoft.AspNetCore.Mvc;
using deloitte_top_core_framework.HttpClients.Models.FormAp.Requests;
using deloitte_top_core_framework.Identity.Azure;

namespace deloitte_top_integration.Infrastructure.Controllers
{
    [AzureAuthorize]
    [ApiController]
    [Route("api/v1/[Controller]")]
    public class FormApController : ControllerBase
    {
        private readonly IFormApIntegService _formApService;

        public FormApController(
            IFormApIntegService formApService)
        {
            _formApService = formApService;
        }

        [HttpGet]
        [Route("GetProfileInfo")]
        public async Task<IActionResult> GetFormApInfoByFormApNumber(string formApNumber, string email)
        {

            var result = await _formApService.GetFormApInfoByFormApNumber(formApNumber, email);
            return Ok(result);
        }

        [HttpGet]
        [Route("GetProfileStatus")]
        public async Task<IActionResult> GetFormApStatusByProfileNumber(string formApNumber)
        {

            var result = await _formApService.GetFormApStatus(formApNumber);
            return Ok(result);
        }

        [HttpPost]
        [Route("ProfileAssociation")]
        public async Task<IActionResult> AssociateWithFormAp(TopFormApAssociationRequest topFormApAssociationRequest)
        {
            var result = await _formApService.AssociateWithFormAp(topFormApAssociationRequest);
            return Ok(result);
        }

        [HttpPost]
        [Route("PushFormApHoursSummary")]
        public async Task<IActionResult> PushOafHoursSummary(TopHoursSummary topHoursSummary)
        {
            var result = await _formApService.PushOafHoursSummary(topHoursSummary);
            return Ok(result);
        }

        [HttpPost]
        [Route("SyncLegalEntity")]
        public async Task<IActionResult> SyncLegalEntity(UpdateLegalEntityRequest updateLegalEntityRequest)
        {
            var result = await _formApService.SyncLegalEntity(updateLegalEntityRequest);
            return Ok(result);
        }
    }
}
