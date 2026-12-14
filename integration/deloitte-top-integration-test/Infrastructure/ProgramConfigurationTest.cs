using Microsoft.Extensions.Configuration;
using Xunit;
using deloitte_top_integration.Infrastructure.Configuration;

namespace deloitte_top_integration_test.Infrastructure
{
    /// <summary>
    /// Unit tests for CORS and security configuration in CorsOriginConfiguration.
    /// These tests ensure that origin extraction and URL parsing logic works correctly.
    /// </summary>
    public class ProgramConfigurationTest
    {
        /// <summary>
        /// Test: GetAllowedOrigins extracts origins from FormAp, MAT, and hourscollection URLs.
        /// </summary>
        [Fact]
        public void GetAllowedOrigins_WithValidUrls_ReturnsUniqueOrigins()
        {
            // Arrange
            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    { "FormAp:url", "https://dmatglobalameifacade.aaps.deloitte.com/api/top/v1/" },
                    { "MAT:url", "https://dmatglobalameifacade.aaps.deloitte.com/api/top/v1/cik-company/" },
                    { "ApiUrls:hourscollection", "https://localhost:5003/" }
                })
                .Build();

            // Act
            var origins = CorsOriginConfiguration.GetAllowedOrigins(config);

            // Assert
            Assert.NotEmpty(origins);
            Assert.Contains("https://dmatglobalameifacade.aaps.deloitte.com", origins);
            Assert.Contains("https://localhost:5003", origins);
            Assert.Equal(2, origins.Length);
        }

        [Fact]
        public void GetAllowedOrigins_WithMixedSchemes_ReturnsBothOrigins()
        {
            // Arrange
            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    { "FormAp:url", "https://external.example.com/api/" },
                    { "MAT:url", "http://internal.example.com/api/" },
                    { "ApiUrls:hourscollection", "https://localhost:5003/" }
                })
                .Build();

            // Act
            var origins = CorsOriginConfiguration.GetAllowedOrigins(config);

            // Assert
            Assert.Contains("https://external.example.com", origins);
            Assert.Contains("http://internal.example.com", origins);
            Assert.Contains("https://localhost:5003", origins);
        }

        [Fact]
        public void GetAllowedOrigins_WithCustomPorts_IncludesPortInOrigin()
        {
            // Arrange
            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    { "FormAp:url", "https://example.com:8443/api/" },
                    { "MAT:url", null },
                    { "ApiUrls:hourscollection", "http://localhost:3000/" }
                })
                .Build();

            // Act
            var origins = CorsOriginConfiguration.GetAllowedOrigins(config);

            // Assert
            Assert.Contains("https://example.com:8443", origins);
            Assert.Contains("http://localhost:3000", origins);
        }

        [Fact]
        public void GetAllowedOrigins_WithNullOrEmptyUrls_IgnoresMissingValues()
        {
            // Arrange
            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    { "FormAp:url", "https://valid.example.com/api/" },
                    { "MAT:url", null },
                    { "ApiUrls:hourscollection", "   " }
                })
                .Build();

            // Act
            var origins = CorsOriginConfiguration.GetAllowedOrigins(config);

            // Assert
            Assert.Single(origins);
            Assert.Contains("https://valid.example.com", origins);
        }

        [Fact]
        public void GetAllowedOrigins_WithAllNullUrls_ReturnsEmptyArray()
        {
            // Arrange
            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    { "FormAp:url", null },
                    { "MAT:url", null },
                    { "ApiUrls:hourscollection", null }
                })
                .Build();

            // Act
            var origins = CorsOriginConfiguration.GetAllowedOrigins(config);

            // Assert
            Assert.Empty(origins);
        }

        [Fact]
        public void GetAllowedOrigins_WithDuplicateOrigins_DeduplicatesCorrectly()
        {
            // Arrange
            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    { "FormAp:url", "HTTPS://EXAMPLE.COM/api/path1" },
                    { "MAT:url", "https://example.com/api/path2" },
                    { "ApiUrls:hourscollection", "https://example.com/" }
                })
                .Build();

            // Act
            var origins = CorsOriginConfiguration.GetAllowedOrigins(config);

            // Assert
            Assert.Single(origins);
        }

        [Fact]
        public void AddOriginFromUrl_WithValidAbsoluteUrl_ExtractsOrigin()
        {
            // Arrange
            var origins = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var url = "https://example.com/api/v1/users";

            // Act
            CorsOriginConfiguration.AddOriginFromUrl(url, origins);

            // Assert
            Assert.Contains("https://example.com", origins);
        }

        [Fact]
        public void AddOriginFromUrl_WithPort_IncludesPortInOrigin()
        {
            // Arrange
            var origins = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var url = "https://api.example.com:8443/data?query=value";

            // Act
            CorsOriginConfiguration.AddOriginFromUrl(url, origins);

            // Assert
            Assert.Contains("https://api.example.com:8443", origins);
        }

        [Fact]
        public void AddOriginFromUrl_WithLocalhost_ExtractsLocalhostOrigin()
        {
            // Arrange
            var origins = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var url = "https://localhost:5005/swagger/ui";

            // Act
            CorsOriginConfiguration.AddOriginFromUrl(url, origins);

            // Assert
            Assert.Contains("https://localhost:5005", origins);
        }

        [Fact]
        public void AddOriginFromUrl_WithNullUrl_DoesNotThrow()
        {
            // Arrange
            var origins = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            string? url = null;

            // Act & Assert (should not throw)
            CorsOriginConfiguration.AddOriginFromUrl(url, origins);

            Assert.Empty(origins);
        }

        [Fact]
        public void AddOriginFromUrl_WithWhitespaceUrl_DoesNotAdd()
        {
            // Arrange
            var origins = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var url = "   ";

            // Act
            CorsOriginConfiguration.AddOriginFromUrl(url, origins);

            // Assert
            Assert.Empty(origins);
        }

        [Fact]
        public void AddOriginFromUrl_WithInvalidUrl_DoesNotThrow()
        {
            // Arrange
            var origins = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var url = "not a valid url at all";

            // Act & Assert (should not throw)
            CorsOriginConfiguration.AddOriginFromUrl(url, origins);

            Assert.Empty(origins);
        }

        [Fact]
        public void AddOriginFromUrl_WithRelativeUrl_IgnoresIt()
        {
            // Arrange
            var origins = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var url = "/api/v1/data";

            // Act
            CorsOriginConfiguration.AddOriginFromUrl(url, origins);

            // Assert
            Assert.Empty(origins);
        }

        [Fact]
        public void AddOriginFromUrl_WithCaseVariation_DeduplicatesCorrectly()
        {
            // Arrange
            var origins = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var url1 = "HTTPS://EXAMPLE.COM/path1";
            var url2 = "https://example.com/path2";

            // Act
            CorsOriginConfiguration.AddOriginFromUrl(url1, origins);
            CorsOriginConfiguration.AddOriginFromUrl(url2, origins);

            // Assert
            Assert.Single(origins);
        }

        [Fact]
        public void AddOriginFromUrl_WithQueryAndFragment_IgnoresThemInOrigin()
        {
            // Arrange
            var origins = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var url = "https://api.example.com:9000/v1/users?filter=active&sort=name#section1";

            // Act
            CorsOriginConfiguration.AddOriginFromUrl(url, origins);

            // Assert
            Assert.Contains("https://api.example.com:9000", origins);
            Assert.Single(origins);
        }

        [Fact]
        public void CorsConfiguration_WithNoValidUrls_ReturnsEmptyArray()
        {
            // Arrange
            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    { "FormAp:url", null },
                    { "MAT:url", null },
                    { "ApiUrls:hourscollection", null }
                })
                .Build();

            // Act
            var origins = CorsOriginConfiguration.GetAllowedOrigins(config);

            // Assert
            Assert.Empty(origins);
        }

        [Fact]
        public void CorsConfiguration_ProductionScenario_ConfiguresMultipleApiEndpoints()
        {
            // Arrange
            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    { "FormAp:url", "https://dmatglobalameifacade.aaps.deloitte.com/api/top/v1/" },
                    { "MAT:url", "https://dmatglobalameifacade.aaps.deloitte.com/api/top/v1/cik-company/" },
                    { "ApiUrls:hourscollection", "https://hours-collection-api.aaps.deloitte.com/" }
                })
                .Build();

            // Act
            var origins = CorsOriginConfiguration.GetAllowedOrigins(config);

            // Assert
            Assert.NotEmpty(origins);
            Assert.Equal(2, origins.Length);
            Assert.Contains("https://dmatglobalameifacade.aaps.deloitte.com", origins);
            Assert.Contains("https://hours-collection-api.aaps.deloitte.com", origins);
        }
    }
}
