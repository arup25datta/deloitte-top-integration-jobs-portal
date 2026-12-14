namespace TopAzureFunctions.BL.Models
{
    public class UserDetailsModel
    {
        public int UserID { get; set; }
        public string UserName { get; set; }

        public bool TermsAccepted { get; set; }

        public int UserTypeId { get; set; }

        public bool IsActive { get; set; }

        public bool DpRegisterPassed { get; set; }

        public bool GlobalUser { get; set; }

        public string Email { get; set; }

        public string UserFullName { get; set; }
        public string IdentityName { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string InviteUser { get; set; }

        public string invitationLink { get; set; }
    }
}
