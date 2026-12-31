using System.Globalization;
using Microsoft.Extensions.Options;
using Moq;
using Umbraco.Cms.Core.HealthChecks;
using Umbraco.Cms.Core.Services;
using jcdcdev.Umbraco.Core.HealthChecks;
using UmbracoConstants = Umbraco.Cms.Core.Constants;

namespace jcdcdev.Umbraco.Core.Tests.HealthChecks;

public class ConfigurationNotNullHealthcheckTests
{
    private sealed class TestSettings
    {
        public string? Value { get; set; }
    }

    [HealthCheck("11111111-1111-1111-1111-111111111111", "Test health check")]
    private sealed class TestHealthCheck : ConfigurationNotNullHealthcheck<TestSettings>
    {
        public TestHealthCheck(ILocalizedTextService textService, IOptions<TestSettings> options) : base(textService, options)
        {
        }

        public string? ItemPathValue { get; set; } = "Umbraco:CMS:Test";
        public string? CurrentValueValue { get; set; } = "current";
        public string? RecommendedValue { get; set; }

        public override string ItemPath => ItemPathValue!;
        public override string ReadMoreLink => string.Empty;
        public override string CurrentValue => CurrentValueValue!;
        protected override string? Recommended => RecommendedValue;
        public TestSettings ExposedOptions => Options;
    }

    private static (TestHealthCheck HealthCheck, Mock<ILocalizedTextService> TextService) Create(
        string? currentValue = "current",
        string? itemPath = "Umbraco:CMS:Test",
        string? recommended = null)
    {
        var textService = new Mock<ILocalizedTextService>();
        textService
            .Setup(x => x.Localize(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CultureInfo?>(), It.IsAny<IDictionary<string, string?>?>()))
            .Returns((string area, string alias, CultureInfo? _, IDictionary<string, string?>? tokens) =>
                $"{area}:{alias}:{string.Join("|", tokens?.Values ?? [])}");
        var options = Options.Create(new TestSettings { Value = "configured" });
        var healthCheck = new TestHealthCheck(textService.Object, options)
        {
            CurrentValueValue = currentValue,
            ItemPathValue = itemPath,
            RecommendedValue = recommended
        };
        return (healthCheck, textService);
    }

    [Fact]
    public void Options_Exposes_Configured_Value()
    {
        var (healthCheck, _) = Create();

        Assert.Equal("configured", healthCheck.ExposedOptions.Value);
    }

    [Fact]
    public void ValueComparisonType_Is_ShouldNotEqual()
    {
        var (healthCheck, _) = Create();

        Assert.Equal(ValueComparisonType.ShouldNotEqual, healthCheck.ValueComparisonType);
    }

    [Fact]
    public void Values_Contains_Null_And_Empty_Only_And_Neither_Is_Recommended()
    {
        var (healthCheck, _) = Create();

        var values = healthCheck.Values.ToArray();

        Assert.Equal(2, values.Length);
        Assert.Contains(values, x => x.Value == null && !x.IsRecommended);
        Assert.Contains(values, x => x.Value == string.Empty && !x.IsRecommended);
    }

    [Fact]
    public void CheckSuccessMessage_Uses_Prefix_And_Tokens()
    {
        var (healthCheck, textService) = Create(currentValue: "abc", itemPath: "Umbraco:CMS:Test");
        IDictionary<string, string?>? capturedTokens = null;
        textService
            .Setup(x => x.Localize("healthcheck", "testSettingsCheckSuccessMessage", It.IsAny<CultureInfo?>(), It.IsAny<IDictionary<string, string?>?>()))
            .Callback((string? _, string? _, CultureInfo? _, IDictionary<string, string?>? tokens) => capturedTokens = tokens)
            .Returns("success");

        var message = healthCheck.CheckSuccessMessage;

        Assert.Equal("success", message);
        Assert.NotNull(capturedTokens);
        Assert.Equal("<code>abc</code>", capturedTokens!["0"]);
        Assert.Equal("<code>Umbraco:CMS:Test</code> | <code>Umbraco__CMS__Test</code>", capturedTokens["1"]);
    }

    [Fact]
    public void CheckSuccessMessage_Displays_Undefined_For_Blank_Current_Value()
    {
        var (healthCheck, _) = Create(currentValue: "   ");

        var message = healthCheck.CheckSuccessMessage;

        Assert.Contains("<em>undefined</em>", message);
    }

    [Fact]
    public void CheckErrorMessage_Uses_Error_Key_When_Recommended_Is_Missing()
    {
        var (healthCheck, textService) = Create(currentValue: "abc", recommended: null);
        IDictionary<string, string?>? capturedTokens = null;
        textService
            .Setup(x => x.Localize("healthcheck", "testSettingsCheckErrorMessage", It.IsAny<CultureInfo?>(), It.IsAny<IDictionary<string, string?>?>()))
            .Callback((string? _, string? _, CultureInfo? _, IDictionary<string, string?>? tokens) => capturedTokens = tokens)
            .Returns("error");

        var message = healthCheck.CheckErrorMessage;

        Assert.Equal("error", message);
        Assert.NotNull(capturedTokens);
        Assert.Equal(2, capturedTokens!.Count);
    }

    [Fact]
    public void CheckErrorMessage_Uses_Recommended_Key_When_Recommended_Is_Set()
    {
        var (healthCheck, textService) = Create(currentValue: "abc", recommended: "def");
        IDictionary<string, string?>? capturedTokens = null;
        textService
            .Setup(x => x.Localize("healthcheck", "testSettingsCheckErrorMessageWithRecommendedValue", It.IsAny<CultureInfo?>(), It.IsAny<IDictionary<string, string?>?>()))
            .Callback((string? _, string? _, CultureInfo? _, IDictionary<string, string?>? tokens) => capturedTokens = tokens)
            .Returns("error-recommended");

        var message = healthCheck.CheckErrorMessage;

        Assert.Equal("error-recommended", message);
        Assert.NotNull(capturedTokens);
        Assert.Equal(3, capturedTokens!.Count);
        Assert.Equal("def", capturedTokens["2"]);
    }
}
