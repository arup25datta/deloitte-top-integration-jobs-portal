using deloitte_top_core_framework.HttpClients.AuditAnalytics.Responses;

namespace deloitte_top_integration.BL.Interfaces
{
    public interface IAuditAnalyticsService
    {
        Task<AuditAnalyticsViewResponse> GetAuditAnalytics(string searchText, int limit, int page);
    }
}
