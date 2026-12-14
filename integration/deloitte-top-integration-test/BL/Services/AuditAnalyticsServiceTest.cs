using AutoBogus;
using deloitte_top_core_framework.Caching.Interfaces;
using deloitte_top_core_framework.Caching.Models;
using deloitte_top_core_framework.HttpClients.AuditAnalytics.Responses;
using deloitte_top_core_framework.HttpClients.Interfaces;
using deloitte_top_integration.BL.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Xunit;

namespace deloitte_top_integration_test.BL.Services
{
    public class AuditAnalyticsServiceTest
    {
        private readonly IAuditAnalytics _aaService;
        private readonly ICacheService _cacheService;
        private readonly ILogger<AuditAnalyticsService> _logger;
        private readonly IConfiguration _configuration;
        public AuditAnalyticsServiceTest()
        {

            _aaService = Substitute.For<IAuditAnalytics>();
            _cacheService = Substitute.For<ICacheService>();
            _logger = Substitute.For<ILogger<AuditAnalyticsService>>();
            _configuration = Substitute.For<IConfiguration>();

            var absoluteExpirationRelativeToNowsection = Substitute.For<IConfigurationSection>();
            absoluteExpirationRelativeToNowsection.Value.Returns("15");
            var slidingExpirationsection = Substitute.For<IConfigurationSection>();
            slidingExpirationsection.Value.Returns("15");
            _configuration.GetSection("CacheExpiration:SlidingExpiration").Returns(slidingExpirationsection);
            _configuration.GetSection("CacheExpiration:AbsoluteExpirationRelativeToNow").Returns(absoluteExpirationRelativeToNowsection);
        }

        [Fact]
        public async Task AuditAnalyticsService_Null()
        {
            string searchText = "sam";
            int pageSize = 1;
            int pageNumber = 1;

            var res = new AuditAnalyticsService(_cacheService, _aaService, _logger, _configuration);
            var resl = await res.GetAuditAnalytics(searchText, pageSize, pageNumber);
            _logger.DidNotReceive().LogInformation("Rediscache stored the GetAuditAnalytics api response from top integration");
            Assert.Null(resl);
        }

        [Fact]
        public async Task GetAuditAnalytics_ReturnsResponse_AndStoresInCache()
        {
            // Arrange
            string searchText = "test";
            int pageSize = 10;
            int pageNumber = 2;
            var expectedResponse = new AuditAnalyticsViewResponse();
            _aaService.GetAuditAnalyticsResponse(searchText, pageSize, pageNumber)
                .Returns(expectedResponse);

            var res = new AuditAnalyticsService(_cacheService, _aaService, _logger, _configuration);

            // Act
            var result = await res.GetAuditAnalytics(searchText, pageSize, pageNumber);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(expectedResponse, result);
            Assert.False(string.IsNullOrEmpty(result.Guid));
            await _cacheService.Received(1).SetValue(result.Guid, expectedResponse, Arg.Any<CacheEntryOptions>());
            _logger.Received(1).LogInformation("Rediscache stored the GetAuditAnalytics api response from top integration");
        }

        [Fact]
        public async Task GetAuditAnalytics_LogsException_WhenCacheFails()
        {
            // Arrange
            string searchText = "test";
            int pageSize = 5;
            int pageNumber = 1;
            var expectedResponse = new AuditAnalyticsViewResponse();
            _aaService.GetAuditAnalyticsResponse(searchText, pageSize, pageNumber)
                .Returns(expectedResponse);

            _cacheService.SetValue(Arg.Any<string>(), Arg.Any<AuditAnalyticsViewResponse>(), Arg.Any<CacheEntryOptions>())
                .Returns(Task.FromException(new Exception("Redis error")));

            var res = new AuditAnalyticsService(_cacheService, _aaService, _logger, _configuration);

            // Act
            var result = await res.GetAuditAnalytics(searchText, pageSize, pageNumber);

            // Assert
            Assert.NotNull(result);
            _logger.Received(1).LogInformation(
                Arg.Is<Exception>(exception => exception.Message == "Redis error"),
                "GetAuditAnalytics Api from top integration exception: requests are taking a long time to process is a sign of poor Redis performance");
        }
    }
}
