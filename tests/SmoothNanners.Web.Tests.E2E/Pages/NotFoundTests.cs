using Microsoft.AspNetCore.Http;
using SmoothNanners.Web.Constants;

namespace SmoothNanners.Web.Tests.E2E.Pages;

internal sealed class NotFoundTests : TestBase
{
    [Test]
    public async Task NotFound_Loads_Success()
    {
        // Act
        var response = await Page.GotoAsync(GetPath(Routes.Pages.NotFound.Get()));

        // Assert
        await Assert.That(response!.Status).IsEqualTo(StatusCodes.Status200OK);
    }

    [Test]
    public async Task NotFound_Title_Is_Error_404()
    {
        // Act
        await Page.GotoAsync(GetPath(Routes.Pages.NotFound.Get()));

        // Assert
        await Expect(Page).ToHaveTitleAsync($"Error: 404 | {AppConstants.SiteName}");
    }

    [Test]
    public async Task NotFound_Error_Message_Is_Displayed()
    {
        // Act
        await Page.GotoAsync(GetPath(Routes.Pages.NotFound.Get()));

        // Assert
        var heading = Page.Locator("h2");
        await Expect(heading).ToHaveCountAsync(1);
        await Expect(heading).ToHaveTextAsync("Error: 404", new() { UseInnerText = true });
    }

    [Test]
    public async Task NotFound_Message_Is_Displayed()
    {
        // Act
        await Page.GotoAsync(GetPath(Routes.Pages.NotFound.Get()));

        // Assert
        var message = Page.Locator("p");
        await Expect(message).ToHaveCountAsync(1);
        await Expect(message).ToHaveTextAsync("The page you are looking for was not found.", new() { UseInnerText = true });
    }

    [Test]
    public async Task NotFound_Back_To_Home_Link_Is_Correct()
    {
        // Act
        await Page.GotoAsync(GetPath(Routes.Pages.NotFound.Get()));

        // Assert
        var backLink = Page.Locator("a:has-text(\"Back to Home\")");
        await Expect(backLink).ToHaveCountAsync(1);
        await Expect(backLink).ToHaveAttributeAsync("href", "/");
        await Expect(backLink).ToHaveTextAsync("Back to Home", new() { UseInnerText = true });
    }

    [Test]
    public async Task NotFound_Noindex_Meta_Tag_Is_Present()
    {
        // Act
        await Page.GotoAsync(GetPath(Routes.Pages.NotFound.Get()));

        // Assert
        var robots = Page.Locator("meta[name=\"robots\"]");
        await Expect(robots).ToHaveCountAsync(1);
        await Expect(robots).ToHaveAttributeAsync("content", "noindex");
    }

    [Test]
    public async Task NotFound_Back_To_Home_Link_Navigates_To_Index()
    {
        // Arrange
        await Page.GotoAsync(GetPath(Routes.Pages.NotFound.Get()));

        var backLink = Page.Locator("a:has-text(\"Back to Home\")");

        // Act
        await backLink.ClickAsync();

        // Assert
        await Expect(Page).ToHaveURLAsync(GetPath(Routes.Pages.Index.Get()));
    }

    [Test]
    public async Task NotFound_No_Console_Errors()
    {
        // Arrange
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

        // Act
        await Page.GotoAsync(GetPath(Routes.Pages.NotFound.Get()));
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // Assert
        await Assert.That(consoleErrors).IsEmpty();
    }

    [Test]
    public async Task NotFound_Header_Hierarchy_Is_Correct()
    {
        // Act
        await Page.GotoAsync(GetPath(Routes.Pages.NotFound.Get()));

        // Assert
        var h1 = Page.Locator("h1");
        await Expect(h1).ToHaveCountAsync(1);
        await Expect(h1).ToHaveTextAsync(AppConstants.SiteName, new() { UseInnerText = true });

        var h2 = Page.Locator("h2");
        await Expect(h2).ToHaveCountAsync(1);
        await Expect(h2).ToHaveTextAsync("Error: 404", new() { UseInnerText = true });
    }
}
