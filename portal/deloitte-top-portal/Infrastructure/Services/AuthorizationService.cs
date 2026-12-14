using deloitte_top_portal.Infrastructure.Interface;
using System.Security.Claims;

namespace deloitte_top_portal.Infrastructure.Services
{
    public class AuthorizationService : IAuthorizationService
    {
        private readonly ILogger<AuthorizationService> _logger;
        private readonly ILoggedOutSessions _loggedOutSessions;

        public AuthorizationService(ILoggedOutSessions loggedOutSessions, ILogger<AuthorizationService> logger)
        {
            _logger = logger;
            _loggedOutSessions = loggedOutSessions;
        }

        public async Task SignOut(string token, ClaimsPrincipal user)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(token);
            ArgumentNullException.ThrowIfNull(user);

#pragma warning disable CA1031 // Do not catch general exception types
            try
            {
                await _loggedOutSessions.UpdateCache(user.FindFirst("uti")?.Value.ToString());
                _logger.LogInformation("Token identifier has been updated in Blocked-out collection");
            }
            catch (Exception)
            {
                _logger.LogError("Unable to read uti from User Claim");
            }
#pragma warning restore CA1031 // Do not catch general exception types
        }

    }
}
