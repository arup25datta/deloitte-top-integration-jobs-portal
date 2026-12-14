namespace deloitte_top_portal.Infrastructure.Interface;

public interface ILoggedOutSessions
{
    Task<bool> IsTokenBlockListed(string TokenUniqueID);
    Task UpdateCache(string? TokenUniqueID);
}