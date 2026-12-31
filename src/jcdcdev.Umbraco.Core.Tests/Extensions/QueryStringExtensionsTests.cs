using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;
using jcdcdev.Umbraco.Core.Extensions;

namespace jcdcdev.Umbraco.Core.Tests.Extensions;

public class QueryStringExtensionsTests
{
    private static IQueryCollection Query(string key, params string?[] values) =>
        new QueryCollection(new Dictionary<string, StringValues>
        {
            [key] = new StringValues(values)
        });

    [Fact]
    public void TryGetIntValue_Returns_Value_For_Valid_Integer()
    {
        var query = Query("page", "3");

        Assert.True(query.TryGetIntValue("page", out var output));
        Assert.Equal(3, output);
    }

    [Fact]
    public void TryGetIntValue_Returns_False_When_Key_Is_Missing()
    {
        var query = Query("page", "3");

        Assert.False(query.TryGetIntValue("other", out var output));
        Assert.Equal(0, output);
    }

    [Fact]
    public void TryGetIntValue_Returns_False_For_Invalid_Value()
    {
        var query = Query("page", "abc");

        Assert.False(query.TryGetIntValue("page", out var output));
        Assert.Equal(0, output);
    }

    [Fact]
    public void TryGetIntValue_Returns_False_For_Overflow()
    {
        var query = Query("page", "999999999999999999999999");

        Assert.False(query.TryGetIntValue("page", out _));
    }

    [Fact]
    public void TryGetIntValue_Parses_Negative_Integer()
    {
        var query = Query("page", "-2");

        Assert.True(query.TryGetIntValue("page", out var output));
        Assert.Equal(-2, output);
    }

    [Fact]
    public void TryGetIntValue_Returns_False_For_Repeated_Key()
    {
        var query = Query("page", "1", "2");

        Assert.False(query.TryGetIntValue("page", out var output));
        Assert.Equal(0, output);
    }

    [Fact]
    public void GetIntFromQueryString_Returns_Value_When_Valid()
    {
        var query = Query("page", "5");

        Assert.Equal(5, query.GetIntFromQueryString("page", 1));
    }

    [Fact]
    public void GetIntFromQueryString_Returns_Fallback_When_Missing_Or_Invalid()
    {
        var query = Query("page", "abc");

        Assert.Equal(2, query.GetIntFromQueryString("page", 2));
        Assert.Equal(2, query.GetIntFromQueryString("missing", 2));
    }

    [Fact]
    public void TryGetStringValue_Returns_True_For_Non_Whitespace_Value()
    {
        var query = Query("search", "hello");

        Assert.True(query.TryGetStringValue("search", out var output));
        Assert.Equal("hello", output);
    }

    [Fact]
    public void TryGetStringValue_Returns_False_When_Key_Is_Missing()
    {
        var query = Query("search", "hello");

        Assert.False(query.TryGetStringValue("other", out var output));
        Assert.Equal(string.Empty, output);
    }

    [Fact]
    public void TryGetStringValue_Returns_False_For_Whitespace_Value()
    {
        var query = Query("search", "   ");

        Assert.False(query.TryGetStringValue("search", out var output));
        Assert.Equal("   ", output);
    }

    [Fact]
    public void TryGetStringValue_Returns_False_For_Empty_Value()
    {
        var query = Query("search", "");

        Assert.False(query.TryGetStringValue("search", out var output));
        Assert.Equal(string.Empty, output);
    }

    [Fact]
    public void TryGetStringValue_Returns_False_For_Repeated_Key()
    {
        var query = Query("search", "one", "two");

        Assert.True(query.TryGetStringValue("search", out var output));
        Assert.Equal("one,two", output);
    }
}
