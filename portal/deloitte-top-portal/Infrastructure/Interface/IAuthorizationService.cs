using System.Security.Claims;

namespace deloitte_top_portal.Infrastructure.Interface;

public interface IAuthorizationService
{
    Task SignOut(string token, ClaimsPrincipal user);
}
