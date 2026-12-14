namespace deloitte_top_integration.BL.Models.DTO.Response.OPM
{
    public class UpdateOpmUserDetailsCommand
    {
        public int Flag { get; set; }
        public int Opm_SyncJobId { get; set; }
        public int Opm_SyncStatusId { get; set; }
        public string? Opm_GlobalPersonIds_Applicable { get; set; }
        public int Opm_GlobalPersonIds_Applicable_Count { get; set; }
        public string? Opm_EmployeeDetails_Applicable { get; set; }
        public int Opm_EmployeeDetails_Applicable_Count { get; set; }
        public string? OPM_ErrorLog { get; set; }
        public string? OPM_JobLog { get; set; }
    }
}
