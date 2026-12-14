using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Xunit;
using TopAzureFunctions.Functions;

namespace TopAzureFunctions.Tests
{
    public class FunctionHealthzHttpTest
    {
        class TestHealthCheckService : HealthCheckService
        {
            private readonly HealthStatus _status;

            public TestHealthCheckService(HealthStatus status = HealthStatus.Healthy)
            {
                _status = status;
            }

            public override Task<HealthReport> CheckHealthAsync(Func<HealthCheckRegistration, bool>? predicate, CancellationToken cancellationToken = default)
            {
                var entries = new Dictionary<string, HealthReportEntry>();
                var report = new HealthReport(entries, _status, TimeSpan.Zero);
                return Task.FromResult(report);
            }
        }

        [Fact]
        public async Task Run_Returns_OkObjectResult_With_HealthyStatus()
        {
            // Arrange
            var healthCheckService = new TestHealthCheckService(HealthStatus.Healthy);
            var function = new FunctionHealthzHttp(healthCheckService);
            var context = new DefaultHttpContext();

            // Act
            var actionResult = await function.Run(context.Request);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(actionResult);
            Assert.Equal("Healthy", okResult.Value);
            Assert.Equal(200, okResult.StatusCode);
        }

        [Fact]
        public async Task Run_Returns_OkObjectResult_With_UnhealthyStatus()
        {
            // Arrange
            var healthCheckService = new TestHealthCheckService(HealthStatus.Unhealthy);
            var function = new FunctionHealthzHttp(healthCheckService);
            var context = new DefaultHttpContext();

            // Act
            var actionResult = await function.Run(context.Request);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(actionResult);
            Assert.Equal("Unhealthy", okResult.Value);
        }
    }
}