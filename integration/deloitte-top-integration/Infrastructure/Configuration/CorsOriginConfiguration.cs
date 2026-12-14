using Microsoft.Extensions.Configuration;

namespace deloitte_top_integration.Infrastructure.Configuration
{
    /// <summary>
    /// Static utility class for CORS origin configuration.
    /// Provides methods to extract and validate CORS allowed origins from application configuration.
    /// This class is used by Program.cs to configure CORS policies safely.
    /// </summary>
    public static class CorsOriginConfiguration
    {
        /// <summary>
        /// Extracts allowed CORS origins from configuration settings.
        /// Reads from FormAp:url, MAT:url, and ApiUrls:hourscollection configuration keys.
        /// </summary>
        /// <param name="configuration">The application configuration.</param>
        /// <returns>Array of unique, case-insensitive origin URLs (scheme://host[:port]).</returns>
        public static string[] GetAllowedOrigins(IConfiguration configuration)
        {
            if (configuration == null)
            {
                throw new ArgumentNullException(nameof(configuration));
            }

            var origins = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            AddOriginFromUrl(configuration["FormAp:url"], origins);
            AddOriginFromUrl(configuration["MAT:url"], origins);
            AddOriginFromUrl(configuration["ApiUrls:hourscollection"], origins);

            return origins.ToArray();
        }

        /// <summary>
        /// Extracts the origin (scheme://host[:port]) from an absolute URL and adds it to the origins set.
        /// </summary>
        /// <param name="url">The URL to extract origin from (can be null or empty).</param>
        /// <param name="origins">The set to add the extracted origin to.</param>
        /// <remarks>
        /// - Silently ignores null, empty, or whitespace-only URLs.
        /// - Silently ignores invalid URLs that cannot be parsed as absolute URIs.
        /// - Extracts only the scheme and host (and port if non-default), discarding path, query, and fragment.
        /// - Uses UriPartial.Authority to combine scheme with host[:port].
        /// - Case-insensitive deduplication is handled by HashSet StringComparer.OrdinalIgnoreCase.
        /// </remarks>
        public static void AddOriginFromUrl(string? url, ISet<string> origins)
        {
            if (origins == null)
            {
                throw new ArgumentNullException(nameof(origins));
            }

            if (string.IsNullOrWhiteSpace(url))
            {
                return;
            }

            if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
            {
                return;
            }

            origins.Add(uri.GetLeftPart(UriPartial.Authority));
        }
    }
}
