namespace deloitte_top_integration.BL.Models.DTO.Response.FormAp
{
    public class ProfileInformationModelDto
    {
        public string ProfileNumber { get; set; }

        public string CIK { get; set; }

        public string ClientName { get; set; }

        public string IssuerName { get; set; }

        public string CountryCode { get; set; }

        public bool IsProfileEligible { get; set; }

        public string FiscalYearEnd { get; set; }

        public string ApprovalDuedate { get; set; }

        public string? DeliverableReleaseDate { get; set; }

        public List<ProfileTeamResponseDto> ProfileTeamMembers { get; set; }
    }
}
