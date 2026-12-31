using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewComponents;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Umbraco.Cms.Core.Cache;
using jcdcdev.Umbraco.Core.Extensions;

namespace jcdcdev.Umbraco.Core.Tests.Extensions;

public class ControllerExtensionsTests
{
    private sealed class TestController : Controller;

    private static (TestController Controller, Mock<IViewComponentDescriptorProvider> Provider) CreateController(params string[] viewComponentNames)
    {
        var descriptors = viewComponentNames
            .Select(name => new ViewComponentDescriptor { ShortName = name })
            .ToArray();
        var provider = new Mock<IViewComponentDescriptorProvider>();
        provider.Setup(x => x.GetViewComponents()).Returns(descriptors);

        var appCaches = new AppCaches(
            new ObjectCacheAppCache(),
            Mock.Of<IRequestCache>(),
            new IsolatedCaches(_ => new ObjectCacheAppCache()));

        var services = new ServiceCollection()
            .AddSingleton(appCaches)
            .AddSingleton(provider.Object)
            .BuildServiceProvider();

        var controller = new TestController
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { RequestServices = services }
            }
        };
        return (controller, provider);
    }

    [Fact]
    public void ViewComponentExists_Returns_True_When_Component_Exists()
    {
        var (controller, _) = CreateController("TestComponent");

        Assert.True(controller.ViewComponentExists("TestComponent"));
    }

    [Fact]
    public void ViewComponentExists_Returns_False_When_Component_Does_Not_Exist()
    {
        var (controller, _) = CreateController("TestComponent");

        Assert.False(controller.ViewComponentExists("MissingComponent"));
    }

    [Fact]
    public void ViewComponentExists_Is_Case_Sensitive()
    {
        var (controller, _) = CreateController("TestComponent");

        Assert.False(controller.ViewComponentExists("testcomponent"));
    }

    [Fact]
    public void ViewComponentExists_Caches_Provider_Results()
    {
        var (controller, provider) = CreateController("TestComponent");

        controller.ViewComponentExists("TestComponent");
        controller.ViewComponentExists("TestComponent");

        provider.Verify(x => x.GetViewComponents(), Times.Once());
    }

    [Fact]
    public async Task RenderViewResultToStringAsync_Throws_When_View_Is_Null()
    {
        var controller = new TestController();
        var result = ViewEngineResult.NotFound("Missing", []);

        await Assert.ThrowsAsync<ArgumentNullException>(() => controller.RenderViewResultToStringAsync(result, null));
    }
}
