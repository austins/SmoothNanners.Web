using Microsoft.Playwright;
using TUnit.Core.Interfaces;

namespace SmoothNanners.Web.Tests.E2E;

internal sealed class TestFixture : IAsyncInitializer, IAsyncDisposable
{
    private AppFactory? _app;

    public AppFactory App => _app ?? throw new InvalidOperationException("The application fixture is not initialized.");

    public static string GetBrowserName()
    {
        var browser = Environment.GetEnvironmentVariable("BROWSER")?.Trim();
        return browser?.ToUpperInvariant() switch
        {
            null or "" or "CHROMIUM" => BrowserType.Chromium,
            "FIREFOX" => BrowserType.Firefox,
            "WEBKIT" => BrowserType.Webkit,
            _ => throw new InvalidOperationException($"BROWSER is '{browser}'. Expected chromium, firefox, or webkit."),
        };
    }

    public Task InitializeAsync()
    {
        var browserName = GetBrowserName();
        var exitCode = Microsoft.Playwright.Program.Main(["install", browserName]);
        if (exitCode != 0)
        {
            throw new InvalidOperationException($"Failed to install the Playwright browser '{browserName}'. Exit code: {exitCode}");
        }

        if (_app is null)
        {
            _app = new AppFactory();
            _app.StartServer();
        }

        return Task.CompletedTask;
    }

    public async ValueTask DisposeAsync()
    {
        if (_app is not null)
        {
            await _app.DisposeAsync();
            _app = null;
        }
    }
}
