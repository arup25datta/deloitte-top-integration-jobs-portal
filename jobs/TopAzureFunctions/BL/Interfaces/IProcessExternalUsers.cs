using TopAzureFunctions.BL.Models;

namespace TopAzureFunctions.BL.Interfaces
{
    public interface IProcessExternalUsers
    {
        Task ProcessExternalUsersInCIAM(CIAMModel cIAMModel);
    }
}
