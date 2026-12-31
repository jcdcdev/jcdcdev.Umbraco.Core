using Microsoft.AspNetCore.Http;
using Moq;
using Serilog.Core;
using Serilog.Events;
using Serilog.Parsing;
using jcdcdev.Umbraco.Core.Extensions;

namespace jcdcdev.Umbraco.Core.Tests.Extensions;

public class LogEventExtensionsTests
{
    private static LogEvent CreateEvent(params LogEventProperty[] properties) =>
        new(DateTimeOffset.UtcNow, LogEventLevel.Information, null, new MessageTemplateParser().Parse("Test"), properties);

    private static Mock<ILogEventPropertyFactory> CreateFactory()
    {
        var factory = new Mock<ILogEventPropertyFactory>();
        factory
            .Setup(x => x.CreateProperty(It.IsAny<string>(), It.IsAny<object?>(), It.IsAny<bool>()))
            .Returns((string name, object? value, bool _) => new LogEventProperty(name, new ScalarValue(value)));
        return factory;
    }

    [Fact]
    public void TryAddHeaderIfExists_Adds_Present_Header()
    {
        var logEvent = CreateEvent();
        var headers = new HeaderDictionary { ["X-Correlation-Id"] = "abc123" };

        var result = logEvent.TryAddHeaderIfExists(CreateFactory().Object, "X-Correlation-Id", headers);

        Assert.True(result);
        Assert.True(logEvent.Properties.TryGetValue("X-Correlation-Id", out var property));
        Assert.Equal("abc123", Assert.IsType<ScalarValue>(property).Value);
    }

    [Fact]
    public void TryAddHeaderIfExists_Returns_False_When_Header_Is_Missing()
    {
        var logEvent = CreateEvent();
        var headers = new HeaderDictionary { ["Other"] = "value" };

        var result = logEvent.TryAddHeaderIfExists(CreateFactory().Object, "X-Correlation-Id", headers);

        Assert.False(result);
        Assert.Empty(logEvent.Properties);
    }

    [Fact]
    public void TryAddOrUpdateProperty_Adds_Property()
    {
        var logEvent = CreateEvent();

        var result = logEvent.TryAddOrUpdateProperty(CreateFactory().Object, "Name", "value");

        Assert.True(result);
        Assert.True(logEvent.Properties.TryGetValue("Name", out var property));
        Assert.Equal("value", Assert.IsType<ScalarValue>(property).Value);
    }

    [Fact]
    public void TryAddOrUpdateProperty_Updates_Existing_Property()
    {
        var logEvent = CreateEvent(new LogEventProperty("Name", new ScalarValue("old")));

        var result = logEvent.TryAddOrUpdateProperty(CreateFactory().Object, "Name", "new");

        Assert.True(result);
        Assert.Single(logEvent.Properties);
        Assert.Equal("new", Assert.IsType<ScalarValue>(logEvent.Properties["Name"]).Value);
    }

    [Fact]
    public void TryAddOrUpdateProperty_Adds_Null_Value()
    {
        var logEvent = CreateEvent();

        var result = logEvent.TryAddOrUpdateProperty(CreateFactory().Object, "Name", null);

        Assert.True(result);
        Assert.True(logEvent.Properties.ContainsKey("Name"));
    }

    [Fact]
    public void TryAddOrUpdateProperty_Returns_False_When_Property_Cannot_Be_Created()
    {
        var logEvent = CreateEvent();
        var factory = new Mock<ILogEventPropertyFactory>();
        factory
            .Setup(x => x.CreateProperty(It.IsAny<string>(), It.IsAny<object?>(), It.IsAny<bool>()))
            .Throws(new InvalidOperationException("boom"));

        var result = logEvent.TryAddOrUpdateProperty(factory.Object, "Name", "value");

        Assert.False(result);
        Assert.Empty(logEvent.Properties);
    }
}
