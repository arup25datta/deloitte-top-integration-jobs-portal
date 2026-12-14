using deloitte_top_core_framework.HttpClients.Models;
using deloitte_top_core_framework.HttpClients.Models.FormAp.Responses;
using deloitte_top_core_framework.HttpClients.Models.HrsCollectionFacade.Request;
using deloitte_top_integration.BL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace deloitte_top_integration.Infrastructure.Controllers
{
    [ApiController]
    [Authorize(Roles = "MATGlobalConsumers, TOPInternalConsumer")]
    [Route("/api/mat-formap/v1/[Controller]")]
    public class ProfileController : ControllerBase
    {
        private readonly IHoursCollectionService _hoursCollectionService;
        public ProfileController(IHoursCollectionService hoursCollectionService)
        {
            _hoursCollectionService = hoursCollectionService;
        }

        [HttpPost]
        [Route("getfirmsbycountry")]
        public async Task<ActionResult> GetFirmsByCountry([FromBody] LegalEntityListRequest LegalEntityListByCountryRequest)
        {

            var formAPSummaryList = await _hoursCollectionService.GetLegalEntitiesbyCountry(LegalEntityListByCountryRequest);
            return Ok(formAPSummaryList);
        }

        [HttpGet]
        [Route("getprofilestatus")]
        public async Task<ActionResult> GetTopProfileStatusForFormAp(string formApNumber)
        {

            var topStatus = await _hoursCollectionService.GetTopProfileStatus(formApNumber);
            return Ok(topStatus);

        }

        [HttpPost]
        [Route("setassociation")]
        public async Task<ActionResult> SetAssociation(AssociationRequest associationRequest)
        {
            var result = await _hoursCollectionService.SetAssociation(associationRequest);

            return Ok(result);
        }

        [HttpPost]
        [Route("updateprofilestatus")]
        public async Task<ActionResult> UpdateTopStatus(UpdateProfileStatusRequest updateProfileStatusRequest)
        {

            var formAp = await _hoursCollectionService.UpdateTopStatus(updateProfileStatusRequest);
            return Ok(formAp);

        }

        [HttpPost]
        [Route("updateprofileinfo")]
        public async Task<IActionResult> UpdateProfileInfo(ProfileInformationModel topProfile)
        {

            var result = await _hoursCollectionService.UpdateProfileInfo(topProfile);
            return Ok(result);
        }
    }
}
