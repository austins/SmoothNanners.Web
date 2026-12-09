using Microsoft.AspNetCore.Http;
using Microsoft.Playwright;
using SmoothNanners.Web.Constants;

namespace SmoothNanners.Web.Tests.E2E.Pages;

internal sealed class NotFoundTests : TestBase
{
    [Test]
    public async Task NotFound_Loads_Success()
    {
        var response = await Page.GotoAsync(GetPath(Routes.Pages.NotFound.Get()));
        await Assert.That(response!.Status).IsEqualTo(StatusCodes.Status200OK);
    }

    [Test]
    public async Task NotFound_Title_Is_Error_404()
    {
        await Page.GotoAsync(GetPath(Routes.Pages.NotFound.Get()));
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        var title = await Page.TitleAsync();
        await Assert.That(title).IsEqualTo($"Error: 404 | {AppConstants.SiteName}");
    }

    [Test]
    public async Task NotFound_Error_Message_Is_Displayed()
    {
        await Page.GotoAsync(GetPath(Routes.Pages.NotFound.Get()));
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        var heading = Page.Locator("h2");
        await Assert.That(await heading.CountAsync()).IsEqualTo(1);

        var headingText = await heading.InnerTextAsync();
        await Assert.That(headingText).IsEqualTo("Error: 404");
    }

    [Test]
    public async Task NotFound_Message_Is_Displayed()
    {
        await Page.GotoAsync(GetPath(Routes.Pages.NotFound.Get()));
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        var message = Page.Locator("p");
        await Assert.That(await message.CountAsync()).IsEqualTo(1);

        var messageText = await message.InnerTextAsync();
        await Assert.That(messageText).IsEqualTo("The page you are looking for was not found.");
    }

    [Test]
    public async Task NotFound_Back_To_Home_Link_Is_Correct()
    {
        await Page.GotoAsync(GetPath(Routes.Pages.NotFound.Get()));
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        var backLink = Page.Locator("a:has-text(\"Back to Home\")");
        await Assert.That(await backLink.CountAsync()).IsEqualTo(1);

        var href = await backLink.Nth(0).GetAttributeAsync("href");
        await Assert.That(href).IsEqualTo("/");

        var linkText = await backLink.Nth(0).InnerTextAsync();
        await Assert.That(linkText).IsEqualTo("Back to Home");
    }

    [Test]
    public async Task NotFound_Noindex_Meta_Tag_Is_Present()
    {
        await Page.GotoAsync(GetPath(Routes.Pages.NotFound.Get()));
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        var robots = Page.Locator("meta[name=\"robots\"]");
        await Assert.That(await robots.CountAsync()).IsEqualTo(1);

        var content = await robots.Nth(0).GetAttributeAsync("content");
        await Assert.That(content).IsEqualTo("noindex");
    }

    [Test]
    public async Task NotFound_Back_To_Home_Link_Navigates_To_Index()
    {
        await Page.GotoAsync(GetPath(Routes.Pages.NotFound.Get()));
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        var backLink = Page.Locator("a:has-text(\"Back to Home\")");
        await backLink.ClickAsync();
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        var uri = new Uri(Page.Url);
        await Assert.That(uri.PathAndQuery).IsEqualTo(GetPath(Routes.Pages.Index.Get()));
    }

    [Test]
    public async Task NotFound_No_Console_Errors()
    {
        var notFoundPath = GetPath(Routes.Pages.NotFound.Get());

        var consoleErrors = new List<string>();
        Page.Console += (_, e) =>
        {
            if (e.Type != "error")
            {
                return;
            }

            var text = e.Text;
            if (text.Contains("Failed to load resource", StringComparison.OrdinalIgnoreCase)
                && text.Contains("404", StringComparison.OrdinalIgnoreCase)
                && Page.Url.Contains(notFoundPath, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            consoleErrors.Add(text);
        };

        await Page.GotoAsync(GetPath(Routes.Pages.NotFound.Get()));
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        await Assert.That(consoleErrors).IsEmpty();
    }

    [Test]
    public async Task NotFound_Header_Hierarchy_Is_Correct()
    {
        await Page.GotoAsync(GetPath(Routes.Pages.NotFound.Get()));
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        var h1 = Page.Locator("h1");
        await Assert.That(await h1.CountAsync()).IsEqualTo(1);

        var h1Text = await h1.Nth(0).InnerTextAsync();
        await Assert.That(h1Text).IsEqualTo(AppConstants.SiteName);

        var h2 = Page.Locator("h2");
        await Assert.That(await h2.CountAsync()).IsEqualTo(1);

        var h2Text = await h2.Nth(0).InnerTextAsync();
        await Assert.That(h2Text).IsEqualTo("Error: 404");
    }
}
