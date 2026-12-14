namespace TopAzureFunctions.BL.Models
{
    public class CIAMModel
    {
        public string InviteUser { get; set; }
        public List<ExternalUser> ExternalUsers { set; get; }
    }
    public class ExternalUser
    {
        public string Name { get; set; }
        public string Email { get; set; }
    }
}
