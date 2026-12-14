using Deloitte.Core.Mapper;
using deloitte_top_core_framework.HttpClients.OPM.Response;
using deloitte_top_integration.BL.Models.DTO.Response.OPM;

namespace deloitte_top_integration.BL.Profiler.OPM
{
    public class GlobalPersonIdProfiler : Profile
    {
        public GlobalPersonIdProfiler()
        {
            CreateMap<GlobalPersonIdResponse, GlobalPersonIdResponseDto>();
        }
    }
}
