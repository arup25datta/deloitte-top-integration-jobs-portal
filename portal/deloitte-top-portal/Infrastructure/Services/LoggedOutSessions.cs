using deloitte_top_core_framework.Caching.Interfaces;
using System.Text.Json;
using System.Text;
using deloitte_top_core_framework.Caching.Models;
using deloitte_top_portal.Infrastructure.Interface;
using System.Diagnostics.CodeAnalysis;

namespace deloitte_top_portal.Infrastructure.Services;

public class LoggedOutSessions : ILoggedOutSessions
{
    private readonly ICacheService _cacheService;
    private readonly ILogger<LoggedOutSessions> _logger;

    public LoggedOutSessions(ICacheService cacheService, ILogger<LoggedOutSessions> logger)
    {
        _cacheService = cacheService;
        _logger = logger;
    }

    [ExcludeFromCodeCoverage]
    public async Task<(bool, string)> GetCachedToken(string TokenUniqueID)
    {
        (bool IsCached, byte[] TokenBytes) cacheData = await _cacheService.TryGetValue<byte[]>(TokenUniqueID);
        string tokenValue = cacheData.IsCached ? Encoding.UTF8.GetString(cacheData.TokenBytes) : string.Empty;
        return (cacheData.IsCached, tokenValue);
    }

    public async Task UpdateCache(string? TokenUniqueID)
    {
        if (string.IsNullOrEmpty(TokenUniqueID)) return;

        try
        {
            (bool IsCached, string TokenValue) tokenData = await GetCachedToken(TokenUniqueID);

            CacheEntryOptions cacheEntryOptions = new CacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(2)
            };

            var valueToStore = Encoding.UTF8.GetBytes(TokenUniqueID);

            if (tokenData.IsCached)
            {
                // update uti if already cached
                await _cacheService.SetValue(TokenUniqueID, valueToStore, cacheEntryOptions);
            }
            else
            {
                // create a new entry in redis 
                await _cacheService.GetOrCreate(TokenUniqueID, valueToStore, cacheEntryOptions);
            }
        }
        catch (Exception)
        {
            _logger.LogWarning("Unable to update blocked out token collection");
        }
    }

    public async Task<bool> IsTokenBlockListed(string TokenUniqueID)
    {
        try
        {
            (bool IsCached, string token) LoggedOutTokens = await GetCachedToken(TokenUniqueID);

            return LoggedOutTokens.IsCached;
        }
        catch (Exception ex)
        {
            _logger.LogWarning($"Error accessing Redis cache - {ex.Message}");
            // Allow user to continue the flow
            return false;
        }
    }

}
