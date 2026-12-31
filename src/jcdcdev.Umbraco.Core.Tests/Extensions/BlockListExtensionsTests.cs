using Moq;
using Umbraco.Cms.Core.Models.Blocks;
using Umbraco.Cms.Core.Models.PublishedContent;
using jcdcdev.Umbraco.Core.Extensions;

namespace jcdcdev.Umbraco.Core.Tests.Extensions;

public interface ITestContent : IPublishedElement;

public interface IOtherTestContent : IPublishedElement;

public interface ITestSettings : IPublishedElement;

public interface IOtherTestSettings : IPublishedElement;

public class BlockListExtensionsTests
{
    private static BlockListItem<ITestContent> ContentBlock() =>
        new(Guid.NewGuid(), Mock.Of<ITestContent>(), null, null);

    private static BlockListItem<IOtherTestContent> OtherContentBlock() =>
        new(Guid.NewGuid(), Mock.Of<IOtherTestContent>(), null, null);

    private static BlockListItem<ITestContent, ITestSettings> ContentAndSettingsBlock() =>
        new(Guid.NewGuid(), Mock.Of<ITestContent>(), Guid.NewGuid(), Mock.Of<ITestSettings>());

    private static BlockListItem<ITestContent, IOtherTestSettings> ContentWithOtherSettingsBlock() =>
        new(Guid.NewGuid(), Mock.Of<ITestContent>(), Guid.NewGuid(), Mock.Of<IOtherTestSettings>());

    [Fact]
    public void Items_Returns_Empty_When_Model_Is_Null()
    {
        Assert.Empty(((IEnumerable<IBlockReference<IPublishedElement, IPublishedElement>>?)null).Items<ITestContent>());
        Assert.Empty(((IEnumerable<IBlockReference<IPublishedElement, IPublishedElement>>?)null).Items<ITestContent, ITestSettings>());
    }

    [Fact]
    public void Items_Filters_Blocks_By_Content_Type_And_Preserves_Order()
    {
        var first = ContentBlock();
        var second = ContentBlock();
        var model = new List<IBlockReference<IPublishedElement, IPublishedElement>>
        {
            first,
            OtherContentBlock(),
            second
        };

        var result = model.Items<ITestContent>();

        Assert.Equal([first, second], result);
    }

    [Fact]
    public void Items_Returns_Empty_When_No_Blocks_Match_Content_Type()
    {
        var model = new List<IBlockReference<IPublishedElement, IPublishedElement>>
        {
            OtherContentBlock()
        };

        Assert.Empty(model.Items<ITestContent>());
    }

    [Fact]
    public void Items_With_Settings_Filters_Blocks_By_Content_And_Settings_Type()
    {
        var matching = ContentAndSettingsBlock();
        var model = new List<IBlockReference<IPublishedElement, IPublishedElement>>
        {
            ContentWithOtherSettingsBlock(),
            matching
        };

        var result = model.Items<ITestContent, ITestSettings>().ToArray();

        Assert.Equal([matching], result);
    }

    [Fact]
    public void Items_With_Settings_Returns_Empty_When_No_Blocks_Match()
    {
        var model = new List<IBlockReference<IPublishedElement, IPublishedElement>>
        {
            OtherContentBlock()
        };

        Assert.Empty(model.Items<ITestContent, ITestSettings>());
    }
}
