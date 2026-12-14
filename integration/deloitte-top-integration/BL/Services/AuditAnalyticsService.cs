using deloitte_top_core_framework.Caching.Interfaces;
using deloitte_top_core_framework.Caching.Models;
using deloitte_top_core_framework.HttpClients.AuditAnalytics.Responses;
using deloitte_top_core_framework.HttpClients.Interfaces;
using deloitte_top_integration.BL.Interfaces;

namespace deloitte_top_integration.BL.Services
{
    public class AuditAnalyticsService : IAuditAnalyticsService
    {
        private readonly IAuditAnalytics _auditAnalytics;
        private readonly ICacheService _cacheService;
        private readonly ILogger<AuditAnalyticsService> _logger;
        private readonly IConfiguration _configuration;
        public AuditAnalyticsService(ICacheService cacheService, IAuditAnalytics auditAnalytics, ILogger<AuditAnalyticsService> logger, IConfiguration configuration)
        {
            _auditAnalytics = auditAnalytics;
            _cacheService = cacheService;
            _logger = logger;
            _configuration = configuration;
        }

        public async Task<AuditAnalyticsViewResponse> GetAuditAnalytics(string searchText, int limit, int page)
        {
            CacheEntryOptions myCache = new CacheEntryOptions();
            Guid guid = Guid.NewGuid();
            AuditAnalyticsViewResponse auditAnalyticsResponse = await _auditAnalytics.GetAuditAnalyticsResponse(searchText, limit, page);
            try
            {
                myCache.SlidingExpiration = TimeSpan.FromMinutes(_configuration.GetValue<int>("CacheExpiration:SlidingExpiration"));
                myCache.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(_configuration.GetValue<int>("CacheExpiration:AbsoluteExpirationRelativeToNow"));
                await _cacheService.SetValue(guid.ToString(), auditAnalyticsResponse, myCache);
                auditAnalyticsResponse.Guid = guid.ToString();
                _logger.LogInformation("Rediscache stored the GetAuditAnalytics api response from top integration");
            }
            catch (Exception ex)
            {
                _logger.LogInformation(ex, "GetAuditAnalytics Api from top integration exception: requests are taking a long time to process is a sign of poor Redis performance");
            }

            return auditAnalyticsResponse;
        }
    }
}
