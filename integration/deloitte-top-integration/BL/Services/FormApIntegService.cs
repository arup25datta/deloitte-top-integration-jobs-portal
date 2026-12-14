using deloitte_top_core_framework.HttpClients.Models.FormAp.Responses;
using deloitte_top_core_framework.HttpClients.Models.FormAp.Requests;
using deloitte_top_core_framework.HttpClients.Interfaces;
using deloitte_top_integration.BL.Interfaces;
using deloitte_top_integration.BL.Models.DTO.Response.FormAp;
using Deloitte.Core.Mapper;

namespace deloitte_top_integration.BL.Services
{
    public class FormApIntegService : IFormApIntegService
    {
        private readonly IFormApService _formApData;
        private readonly IMapper _mapper;

        public FormApIntegService(IFormApService formApData, IMapper mapper)
        {
            _formApData = formApData;
            _mapper = mapper;
        }

        public async Task<FormApResponseDto> GetFormApInfoByFormApNumber(string formApNumber, string email)
        {
            var response = await _formApData.GetFormApInfoByFormApNumber(formApNumber, email);

            return _mapper.Get<FormApResponseDto>(response);
        }

        public async Task<FormApStatusResponse> GetFormApStatus(string formApNumber)
        {
            FormApStatusResponse formApStatusResponse = null;

            formApStatusResponse = await _formApData.GetFormApStatusByFormApNumber(formApNumber);

            return formApStatusResponse;
        }

        public async Task<string> AssociateWithFormAp(TopFormApAssociationRequest topFormApAssociationRequest)
        {
            return await _formApData.AssociateWithFormAp(topFormApAssociationRequest);
        }

        public async Task<string> PushOafHoursSummary(TopHoursSummary topHoursSummary)
        {
            return await _formApData.PushOafHoursSummary(topHoursSummary);
        }

        public async Task<string> SyncLegalEntity(UpdateLegalEntityRequest updateLegalEntityRequest)
        {
            return await _formApData.SyncLegalEntity(updateLegalEntityRequest);
        }
    }
}
