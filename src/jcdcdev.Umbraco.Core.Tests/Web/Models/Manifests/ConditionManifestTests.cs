using jcdcdev.Umbraco.Core.Web.Models.Manifests;
using CoreConstants = jcdcdev.Umbraco.Core.Constants;

namespace jcdcdev.Umbraco.Core.Tests.Web.Models.Manifests;

public class ConditionManifestTests
{
    [Fact]
    public void For_Sets_Alias_And_Leaves_Other_Values_Unset()
    {
        var manifest = ConditionManifest.For("My.Condition");

        Assert.Equal("My.Condition", manifest.Alias);
        Assert.Null(manifest.Match);
        Assert.Null(manifest.OneOf);
        Assert.Null(manifest.AllOf);
        Assert.Null(manifest.NoneOf);
        Assert.Null(manifest.Frequency);
        Assert.Null(manifest.Offset);
    }

    [Fact]
    public void WithMatch_Creates_New_Manifest_Without_Mutating_Original()
    {
        IConditionManifestBuilder builder = ConditionManifest.For("My.Condition");

        var withString = builder.WithMatch("value");
        var withBool = builder.WithMatch(true);
        var withInt = builder.WithMatch(42);

        Assert.Null(builder.Match);
        Assert.Equal("value", withString.Match);
        Assert.Equal(true, withBool.Match);
        Assert.Equal(42, withInt.Match);
        Assert.Equal("My.Condition", withString.Alias);
    }

    [Fact]
    public void WithCollections_Map_Values_To_Object_Arrays()
    {
        IConditionManifestBuilder builder = ConditionManifest.For("My.Condition");

        var oneOf = builder.WithOneOf("a", "b");
        var allOf = builder.WithAllOf("c");
        var noneOf = builder.WithNoneOf("d", "e");

        Assert.Equal(new object[] { "a", "b" }, oneOf.OneOf);
        Assert.Equal(new object[] { "c" }, allOf.AllOf);
        Assert.Equal(new object[] { "d", "e" }, noneOf.NoneOf);
        Assert.Null(builder.OneOf);
    }

    [Fact]
    public void Switch_Sets_Frequency()
    {
        var manifest = ConditionManifest.Switch(30);

        Assert.Equal(CoreConstants.Conditions.Switch, manifest.Alias);
        Assert.Equal(30, manifest.Frequency);
    }

    [Fact]
    public void Delay_Sets_Offset()
    {
        var manifest = ConditionManifest.Delay(500);

        Assert.Equal(CoreConstants.Conditions.Delay, manifest.Alias);
        Assert.Equal(500, manifest.Offset);
    }

    [Fact]
    public void BooleanFactories_Set_Expected_Match_Values()
    {
        Assert.Equal(true, ConditionManifest.IsRoutableContext().Match);
        Assert.Equal(false, ConditionManifest.IsRoutableContext(false).Match);
        Assert.Equal(true, ConditionManifest.WorkspaceEntityIsNew().Match);
    }

    [Fact]
    public void SectionAlias_Single_Value_Sets_Match()
    {
        var manifest = ConditionManifest.SectionAlias("Umb.Section.Content");

        Assert.Equal(CoreConstants.Conditions.SectionAlias, manifest.Alias);
        Assert.Equal("Umb.Section.Content", manifest.Match);
        Assert.Null(manifest.OneOf);
    }

    [Fact]
    public void SectionAlias_Multiple_Values_Sets_OneOf()
    {
        var manifest = ConditionManifest.SectionAlias("Umb.Section.Content", "Umb.Section.Media");

        Assert.Equal(CoreConstants.Conditions.SectionAlias, manifest.Alias);
        Assert.Null(manifest.Match);
        Assert.Equal(new object[] { "Umb.Section.Content", "Umb.Section.Media" }, manifest.OneOf);
    }

    [Fact]
    public void WorkspaceContentTypeAlias_Multiple_Values_Sets_OneOf()
    {
        var manifest = ConditionManifest.WorkspaceContentTypeAlias("page", "home");

        Assert.Equal(CoreConstants.Conditions.WorkspaceContentTypeAlias, manifest.Alias);
        Assert.Equal(new object[] { "page", "home" }, manifest.OneOf);
    }

    [Fact]
    public void NamedFactories_Use_Expected_Aliases()
    {
        Assert.Equal(CoreConstants.Conditions.InModal, ConditionManifest.InModal().Alias);
        Assert.Equal(CoreConstants.Conditions.MultipleAppLanguages, ConditionManifest.MultipleAppLanguages().Alias);
        Assert.Equal(CoreConstants.Conditions.ServerIsProductionMode, ConditionManifest.ServerIsProductionMode().Alias);
        Assert.Equal(CoreConstants.Conditions.SectionUserPermission, ConditionManifest.SectionUserPermission("Umb.Section.Content").Alias);
    }
}
