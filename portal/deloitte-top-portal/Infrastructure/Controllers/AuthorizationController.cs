using IAuthorizationService = deloitte_top_portal.Infrastructure.Interface.IAuthorizationService;

namespace deloitte_top_portal.Infrastructure.Controllers;

[ApiController]
[Route("authorization")]
[AzureAuthorize]
public class AuthorizationController : ControllerBase
{
    private readonly IAuthorizationService _authorizationService;

    public AuthorizationController(IAuthorizationService authorizationService)
    {
        _authorizationService = authorizationService;
    }

    [Route("signin")]
    [HttpPost]
    public IActionResult SignIn() => Ok();

    [Route("signout")]
    [HttpPost]
    public new async Task<IActionResult> SignOut()
    {
        var token = Request.Headers.Authorization.ToString();
        await _authorizationService.SignOut(token, User);

        return Ok();
    }

}
