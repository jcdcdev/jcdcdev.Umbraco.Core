using Moq;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models;
using jcdcdev.Umbraco.Core.Extensions;
using UmbracoConstants = Umbraco.Cms.Core.Constants;

namespace jcdcdev.Umbraco.Core.Tests.Extensions;

public class EditorDetectionExtensionsTests
{
    [Theory]
    [InlineData(UmbracoConstants.PropertyEditors.Aliases.TextBox)]
    [InlineData("umbraco.textbox")]
    [InlineData(UmbracoConstants.PropertyEditors.Aliases.RichText)]
    [InlineData(UmbracoConstants.PropertyEditors.Aliases.BlockList)]
    public void IsUmbracoEditor_Returns_True_For_Known_Alias(string alias)
    {
        var dataType = new Mock<IDataType>();
        dataType.Setup(x => x.EditorAlias).Returns(alias);

        Assert.True(dataType.Object.IsUmbracoEditor());
    }

    [Theory]
    [InlineData("My.Custom.Editor")]
    [InlineData("")]
    public void IsUmbracoEditor_Returns_False_For_Unknown_Alias(string alias)
    {
        var dataType = new Mock<IDataType>();
        dataType.Setup(x => x.EditorAlias).Returns(alias);

        Assert.False(dataType.Object.IsUmbracoEditor());
    }

    [Fact]
    public void IsInternalUmbracoEditor_Returns_True_For_Known_Key()
    {
        var dataType = new Mock<IDataType>();
        dataType.Setup(x => x.Key).Returns(UmbracoConstants.DataTypes.Guids.ContentPickerGuid);

        Assert.True(dataType.Object.IsInternalUmbracoEditor());
    }

    [Fact]
    public void IsInternalUmbracoEditor_Returns_False_For_Unknown_Key()
    {
        var dataType = new Mock<IDataType>();
        dataType.Setup(x => x.Key).Returns(Guid.NewGuid());

        Assert.False(dataType.Object.IsInternalUmbracoEditor());
    }

    [Theory]
    [InlineData(UmbracoConstants.Conventions.MediaTypes.Image)]
    [InlineData(UmbracoConstants.Conventions.MediaTypes.File)]
    [InlineData("image")]
    public void MediaType_IsInternal_Returns_True_For_Known_Alias(string alias)
    {
        var mediaType = new Mock<IMediaType>();
        mediaType.Setup(x => x.Alias).Returns(alias);

        Assert.True(mediaType.Object.IsInternal());
    }

    [Theory]
    [InlineData("My.Custom.MediaType")]
    [InlineData("")]
    public void MediaType_IsInternal_Returns_False_For_Unknown_Alias(string alias)
    {
        var mediaType = new Mock<IMediaType>();
        mediaType.Setup(x => x.Alias).Returns(alias);

        Assert.False(mediaType.Object.IsInternal());
    }
}
