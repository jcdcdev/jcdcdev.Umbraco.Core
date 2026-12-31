using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Models.PublishedContent;
using jcdcdev.Umbraco.Core.Extensions;

namespace jcdcdev.Umbraco.Core.Tests.Extensions;

public class LinkExtensionsTests
{
    private static Link InternalLink(string url) => new() { Type = LinkType.External, Url = url };

    [Fact]
    public void Url_Returns_Empty_For_Null_Link()
    {
        Assert.Equal(string.Empty, ((Link?)null).Url());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Url_Returns_Empty_For_Blank_Url(string? url)
    {
        var link = new Link { Type = LinkType.External, Url = url! };

        Assert.Equal(string.Empty, link.Url());
    }

    [Theory]
    [InlineData("https://example.com")]
    [InlineData("http://example.com/path?x=1")]
    [InlineData("mailto:test@example.com")]
    public void Url_Returns_External_Url_Unchanged(string url)
    {
        var link = new Link { Type = LinkType.External, Url = url };

        Assert.Equal(url, link.Url());
    }

    [Fact]
    public void BuildInternalUrl_Returns_Relative_Path_For_Default_Mode()
    {
        var link = InternalLink("/foo/bar?x=1&y=2");

        var result = LinkExtensions.BuildInternalUrl(link, new Uri("https://example.com/"), UrlMode.Default);

        Assert.Equal("/foo/bar?x=1&y=2", result);
    }

    [Fact]
    public void BuildInternalUrl_Returns_Relative_Path_For_Relative_Mode()
    {
        var link = InternalLink("/foo");

        var result = LinkExtensions.BuildInternalUrl(link, new Uri("https://example.com/"), UrlMode.Relative);

        Assert.Equal("/foo", result);
    }

    [Fact]
    public void BuildInternalUrl_Returns_Absolute_Url_For_Absolute_Mode()
    {
        var link = InternalLink("/foo/bar?x=1");

        var result = LinkExtensions.BuildInternalUrl(link, new Uri("http://localhost:44300/base/"), UrlMode.Absolute);

        Assert.Equal("https://localhost/foo/bar?x=1", result);
    }

    [Fact]
    public void BuildInternalUrl_Returns_Absolute_Url_Without_Query()
    {
        var link = InternalLink("/foo");

        var result = LinkExtensions.BuildInternalUrl(link, new Uri("https://example.com/"), UrlMode.Absolute);

        Assert.Equal("https://example.com/foo", result);
    }

    [Theory]
    [InlineData("relative/path")]
    [InlineData("relative/path?x=1")]
    public void BuildInternalUrl_Returns_Relative_Url_Without_Leading_Slash_Unchanged(string url)
    {
        var link = InternalLink(url);

        var result = LinkExtensions.BuildInternalUrl(link, new Uri("https://example.com/"), UrlMode.Absolute);

        Assert.Equal(url, result);
    }
}
