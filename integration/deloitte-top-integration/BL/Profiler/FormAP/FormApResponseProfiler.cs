using Deloitte.Core.Mapper;
using deloitte_top_core_framework.HttpClients.Models.FormAp.Responses;
using deloitte_top_integration.BL.Models.DTO.Response.FormAp;

namespace deloitte_top_integration.BL.Profiler.FormAP
{
    public class FormApResponseProfiler : Profile
    {
        public FormApResponseProfiler()
        {
            CreateMap<ProfileTeamResponse, ProfileTeamResponseDto>();
            CreateMap<InitiatorResponse, InitiatorResponseDto>();
            CreateMap<FormApResponse, FormApResponseDto>();
        }
    }
}
