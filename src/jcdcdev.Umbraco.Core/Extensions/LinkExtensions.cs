using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.DependencyInjection;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Web;
using Umbraco.Extensions;

namespace jcdcdev.Umbraco.Core.Extensions;

public static class LinkExtensions
{
    public static string? Url(this Link? link, UrlMode mode = UrlMode.Default)
    {
        if (link == null || link.Url.IsNullOrWhiteSpace())
        {
            return string.Empty;
        }

        if (link.Type == LinkType.External)
        {
            return link.Url;
        }

        try
        {
            var applicationUrl = StaticServiceProvider.Instance.GetRequiredService<IUmbracoContextAccessor>().GetRequiredUmbracoContext().CleanedUmbracoUrl;
            return BuildInternalUrl(link, applicationUrl, mode);
        }
        catch (Exception e)
        {
            StaticApplicationLogging.Logger.LogError(e, "Error getting application URL");
        }

        return string.Empty;
    }

    internal static string BuildInternalUrl(Link link, Uri applicationUrl, UrlMode mode)
    {
        var url = link.Url;
        if (string.IsNullOrWhiteSpace(url))
        {
            return string.Empty;
        }

        var pathAndQuery = url.Split("?");
        var path = pathAndQuery[0];
        var query = pathAndQuery.Length > 1 ? pathAndQuery[1] : string.Empty;
        if (!path.StartsWith("/"))
        {
            return url;
        }

        if (mode != UrlMode.Absolute)
        {
            return string.IsNullOrEmpty(query) ? path : $"{path}?{query}";
        }

        var b = new UriBuilder(applicationUrl)
        {
            Scheme = "https",
            Port = -1,
            Path = path,
            Query = query
        };

        return b.Uri.ToString();
    }
}
