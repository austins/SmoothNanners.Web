using Microsoft.Playwright;
using SafeRouting;

namespace SmoothNanners.Web.Tests.E2E;

/// <summary>
/// Provides shared routing and browser-page helpers for end-to-end tests.
/// </summary>
[Collection(nameof(TestCollection))]
public abstract class TestBase : IAsyncDisposable
{
    private readonly TestFixture _fixture;
    private readonly List<IPage> _pages = [];

    /// <summary>
    /// Initializes a new instance of the <see cref="TestBase"/> class.
    /// </summary>
    /// <param name="fixture">The fixture providing the application and browser resources.</param>
    protected TestBase(TestFixture fixture)
    {
        _fixture = fixture;
    }

    /// <summary>
    /// Releases the browser contexts created during the test.
    /// </summary>
    /// <returns>A value task representing the asynchronous disposal operation.</returns>
    public async ValueTask DisposeAsync()
    {
        await DisposeAsyncCore();
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Closes the browser contexts for all tracked pages.
    /// </summary>
    /// <returns>A value task representing the asynchronous disposal operation.</returns>
    protected virtual async ValueTask DisposeAsyncCore()
    {
        foreach (var page in _pages)
        {
            await page.Context.CloseAsync();
        }

        _pages.Clear();
    }

    /// <summary>
    /// Generates an application-relative path for the specified route.
    /// </summary>
    /// <param name="routeValues">The route values used to generate the path.</param>
    /// <returns>The generated route path.</returns>
    protected string GetPath(IRouteValues routeValues)
    {
        return routeValues.Path(_fixture.LinkGenerator!);
    }

    /// <summary>
    /// Creates an isolated browser page using the test application's base URL.
    /// </summary>
    /// <param name="isJsEnabled">Whether JavaScript is enabled for the page.</param>
    /// <returns>A task containing the newly created browser page.</returns>
    protected async Task<IPage> CreatePageAsync(bool isJsEnabled = true)
    {
        var page = await _fixture.Browser!.NewPageAsync(
            new BrowserNewPageOptions
            {
                BaseURL = _fixture.BaseAddress!.AbsoluteUri,
                JavaScriptEnabled = isJsEnabled,
            });

        _pages.Add(page);

        return page;
    }
}
