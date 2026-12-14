using deloitte_top_core_framework.HttpClients.AuditAnalytics.Responses;
using deloitte_top_integration.BL.Interfaces;
using deloitte_top_integration.Infrastructure.Controllers;
using NSubstitute;
using Xunit;

namespace deloitte_top_integration_test.Infrastructure.Controllers
{
    public class AuditAnalyticsControllerTest
    {
        private readonly IAuditAnalyticsService _aaService;
        public AuditAnalyticsControllerTest()
        {
            _aaService = Substitute.For<IAuditAnalyticsService>();
        }
        [Fact]
        public async Task GetStateList_NotNullTest()
        {
            string searchText = "Mat";
            int pageSize = 10;
            int pageNumber = 100;

            AuditAnalyticsViewResponse auditAnalyticsViewResponse = new AuditAnalyticsViewResponse();
            auditAnalyticsViewResponse.content = new List<AuditAnalyticsModel>();

            var company_one = new AuditAnalyticsModel
            {
                CIK = "0001890785",
                CompanyName = "Audittest10005"
            };
            var company_Two = new AuditAnalyticsModel
            {
                CIK = "0001890785",
                CompanyName = "Audittest10005"
            };

            var pagination = new Pagination()
            {
                totalCount = 2,
                pageSize = 2
            };

            auditAnalyticsViewResponse.content.Add(company_one);
            auditAnalyticsViewResponse.content.Add(company_Two);
            auditAnalyticsViewResponse.pagination = pagination;

            _aaService.GetAuditAnalytics(searchText, pageSize, pageNumber).Returns(auditAnalyticsViewResponse);
            var mainresult = new AuditAnalyticsController(_aaService);
            var result = await mainresult.GetAuditAnalytics(searchText, pageSize, pageNumber);
            Assert.NotNull(result);
        }
    }
}