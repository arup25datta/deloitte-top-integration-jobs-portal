using System.Globalization;

namespace deloitte_top_portal.Infrastructure.OcelotFramework;

public static class OcelotConfigurationExtensions
{
    // ocelot.json Configuration.
    private const string OcelotSectionName = "Ocelot";
    private const string RoutesSectionName = "Routes";
    private const string GlobalRouteConfigurationSectionName = "GlobalRouteConfiguration";

    // appsettings.json Configuration.
    private const string ApiUrlsSectionName = "ApiUrls";

    // place holder for ocelot reroute settings
    private const string UpstreamPathTemplateKey = "Routes:{0}:UpstreamPathTemplate";
    private const string DownstreamSchemeKey = "Routes:{0}:DownstreamScheme";
    private const string DownstreamPathTemplateKey = "Routes:{0}:DownstreamPathTemplate";
    private const string ApiPrefix = "/api";
    private const int DefaultPort = 443;

    public static IConfigurationRoot GetOcelotConfiguration(this IConfiguration configuration)
    {
        _ = configuration ?? throw new ArgumentNullException(nameof(configuration));

        var ocelotConfigurationBuilder = new ConfigurationBuilder();

        var routes = GetOcelotRoutes(configuration);
        ocelotConfigurationBuilder.AddInMemoryCollection(
            routes.Select(r => new KeyValuePair<string, string?>(r.Key, r.Value)));
        return ocelotConfigurationBuilder.Build();
    }

    private static IDictionary<string, string> GetOcelotRoutes(IConfiguration configuration)
    {
        var routes = new Dictionary<string, string>();
        var index = 0;

        //
        var globalRouteConfigurationData = GetValuesFromSection(GetOcelotGlobalRoutesSection(configuration));

        foreach (var routeSection in GetOcelotRouteSection(configuration).GetChildren())
        {
            var serviceRoute = GetServiceRoute(configuration, globalRouteConfigurationData, routeSection, index);
            routes = routes.MergeLeft(serviceRoute);
            index++;
        }

        return routes;

        static IDictionary<string, string> GetServiceRoute(IConfiguration configuration, IDictionary<string, string> globalRouteConfigurationData, IConfigurationSection routeSection, int index)
        {
            var upstreamPathTemplateKey = string.Format(CultureInfo.CurrentCulture, UpstreamPathTemplateKey, index);
            var downstreamSchemeKey = string.Format(CultureInfo.CurrentCulture, DownstreamSchemeKey, index);
            var downstreamPathTemplateKey = string.Format(CultureInfo.CurrentCulture, DownstreamPathTemplateKey, index);
            //
            var defaultRoute = GetRoute(configuration, globalRouteConfigurationData, routeSection, index);           
            defaultRoute[downstreamSchemeKey] = "https";
            defaultRoute[downstreamPathTemplateKey] = ApiPrefix + defaultRoute[downstreamPathTemplateKey];

            return defaultRoute;
        }

        static IDictionary<string, string> GetRoute(IConfiguration configuration, IDictionary<string, string> globalRouteConfigurationData, IConfigurationSection routeSection, int index)
        {
            var routeSectionData = GetValuesFromSection(routeSection, value => value.Replace($"{OcelotSectionName}:{RoutesSectionName}:{routeSection.Key}", $"{RoutesSectionName}:{index}", StringComparison.OrdinalIgnoreCase));
            var globalSectionData = globalRouteConfigurationData
                .ToDictionary(k => k.Key.Replace($"{OcelotSectionName}:{GlobalRouteConfigurationSectionName}", $"{RoutesSectionName}:{index}", StringComparison.OrdinalIgnoreCase), v => v.Value);

            var portAndHost = GetDownstreamHostAndPortsUseApiUrls(configuration, index, routeSection.Key);
            return routeSectionData.MergeLeft(globalSectionData).MergeLeft(portAndHost);
        }

        static IDictionary<string, string> GetDownstreamHostAndPortsUseApiUrls(IConfiguration configuration, int index, string serviceName)
        {
            var apiUrlsSection = configuration.GetSection(ApiUrlsSectionName);
            var url = apiUrlsSection.GetValue<string>(serviceName) ?? apiUrlsSection.GetValue<string>(serviceName.Replace("-wss", string.Empty, StringComparison.InvariantCultureIgnoreCase));
            var x = $"{RoutesSectionName}:{index}:DownstreamHostAndPorts:{index}:host";
            var host = url;
            var port = DefaultPort;

            if (Uri.TryCreate(url, UriKind.Absolute, out var uri))
            {
                host = uri.Host;
                port = uri.Port;
            }

            return new Dictionary<string, string>
            {
                { $"{RoutesSectionName}:{index}:DownstreamHostAndPorts:0:Host", host },
                { $"{RoutesSectionName}:{index}:DownstreamHostAndPorts:0:Port", port.ToString(CultureInfo.InvariantCulture) }
            };
        }
    }

    private static IDictionary<string, string> GetValuesFromSection(IConfigurationSection section, Func<string, string> transformKey = null)
    {
        var dict = new Dictionary<string, string>();
        ValuesFromSection(section, dict, transformKey);

        return dict;
    }

    private static void ValuesFromSection(IConfigurationSection section, IDictionary<string, string> result, Func<string, string> transformKey = null)
    {
        foreach (var item in section.GetChildren())
        {
            if (item.Value == null)
            {
                ValuesFromSection(item, result, transformKey);
            }
            else
            {
                var key = transformKey != null ? transformKey(item.Path) : item.Path;
                result.Add(key, item.Value);
            }
        }
    }

    private static Dictionary<string, string> MergeLeft(this IDictionary<string, string> left, IDictionary<string, string> right)
    {
        return left.Concat(right).GroupBy(x => x.Key).ToDictionary(k => k.Key, v => v.First().Value);
    }

    private static IConfigurationSection GetOcelotRouteSection(IConfiguration configuration) => configuration.GetSection(OcelotSectionName).GetSection(RoutesSectionName);

    private static IConfigurationSection GetOcelotGlobalRoutesSection(IConfiguration configuration) => configuration.GetSection(OcelotSectionName).GetSection(GlobalRouteConfigurationSectionName);

}
