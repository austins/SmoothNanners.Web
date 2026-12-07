using Microsoft.AspNetCore.Routing;
using Microsoft.Playwright;
using Microsoft.Playwright.TestAdapter;
using Microsoft.Testing.Platform.Services;

namespace SmoothNanners.Web.Tests.E2E;

/// <summary>
/// Manages the application host and Playwright browser shared by end-to-end tests.
/// </summary>
public sealed class TestFixture : IAsyncLifetime
{
    private AppFactory? _appFactory;
    private IPlaywright? _playwright;

    /// <summary>
    /// Gets the test application's base address, or <see langword="null"/> before initialization.
    /// </summary>
    public Uri? BaseAddress { get; private set; }

    /// <summary>
    /// Gets the application's link generator, or <see langword="null"/> before initialization.
    /// </summary>
    public LinkGenerator? LinkGenerator { get; private set; }

    /// <summary>
    /// Gets the shared Playwright browser, or <see langword="null"/> before initialization.
    /// </summary>
    public IBrowser? Browser { get; private set; }

    /// <summary>
    /// Installs the configured browser and initializes the application host and browser resources.
    /// </summary>
    /// <returns>A value task representing the asynchronous initialization operation.</returns>
    public async ValueTask InitializeAsync()
    {
        var exitCode = Microsoft.Playwright.Program.Main(["install", PlaywrightSettingsProvider.BrowserName]);
        if (exitCode != 0)
        {
            throw new InvalidOperationException($"Failed to install Playwright browser. Exit code: {exitCode}");
        }

        try
        {
#pragma warning disable IDISP003
            _appFactory = new AppFactory();
            _playwright = await Playwright.CreateAsync();
#pragma warning restore IDISP003

            BaseAddress = _appFactory.ClientOptions.BaseAddress;
            LinkGenerator = _appFactory.Services.GetRequiredService<LinkGenerator>();
            Browser = await _playwright[PlaywrightSettingsProvider.BrowserName].LaunchAsync();
        }
        catch
        {
            await DisposeAsync();
            throw;
        }
    }

    /// <summary>
    /// Releases the browser, Playwright, and application host resources.
    /// </summary>
    /// <returns>A value task representing the asynchronous disposal operation.</returns>
    public async ValueTask DisposeAsync()
    {
        if (Browser is not null)
        {
            await Browser.DisposeAsync();
            Browser = null;
        }

        _playwright?.Dispose();
        _playwright = null;

        if (_appFactory is not null)
        {
            await _appFactory.DisposeAsync();
            _appFactory = null;
        }

        BaseAddress = null;
        LinkGenerator = null;
    }
}

/// <summary>
/// Groups end-to-end tests that share a <see cref="TestFixture"/>.
/// </summary>
[CollectionDefinition(nameof(TestCollection))]
#pragma warning disable CA1711 // xUnit collection definitions are named *Collection by convention.
public sealed class TestCollection : ICollectionFixture<TestFixture>;
#pragma warning restore CA1711
