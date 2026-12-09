using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Playwright;
using SafeRouting;
using TUnit.Playwright;

namespace SmoothNanners.Web.Tests.E2E;

internal abstract class TestBase : PageTest
{
    protected const string DisableJavaScript = nameof(DisableJavaScript);

    [ClassDataSource<TestFixture>(Shared = SharedType.PerTestSession)]
    public TestFixture Fixture { get; init; } = null!;

    public override string BrowserName => TestFixture.GetBrowserName();

    public override BrowserNewContextOptions ContextOptions(TestContext testContext)
    {
        var options = base.ContextOptions(testContext);
        options.BaseURL = Fixture.App.ClientOptions.BaseAddress.AbsoluteUri;
        options.JavaScriptEnabled = !testContext.Metadata.TestDetails.CustomProperties.ContainsKey(DisableJavaScript);
        return options;
    }

    protected string GetPath(IRouteValues routeValues)
    {
        return routeValues.Path(Fixture.App.Services.GetRequiredService<LinkGenerator>());
    }
}
