using jcdcdev.Umbraco.Core.Extensions;

namespace jcdcdev.Umbraco.Core.Tests.Extensions;

public class EnvironmentExtensionsTests
{
    [Fact]
    public void ToSemVer_Returns_Null_For_Null_Version()
    {
        Assert.Null(((Version?)null).ToSemVer());
    }

    [Fact]
    public void ToSemVer_Converts_Three_Part_Version()
    {
        var result = new Version(1, 2, 3).ToSemVer();

        Assert.NotNull(result);
        Assert.Equal("1.2.3", result.ToString());
    }

    [Fact]
    public void ToSemVer_Returns_Null_When_Build_Is_Not_Specified()
    {
        Assert.Null(new Version(1, 2).ToSemVer());
    }

    [Fact]
    public void ToSemVer_Ignores_Revision()
    {
        var result = new Version(1, 2, 3, 4).ToSemVer();

        Assert.NotNull(result);
        Assert.Equal("1.2.3", result.ToString());
    }

    [Fact]
    public void ToSemVer_Converts_Zero_Version()
    {
        var result = new Version(0, 0, 0).ToSemVer();

        Assert.NotNull(result);
        Assert.Equal("0.0.0", result.ToString());
    }
}
