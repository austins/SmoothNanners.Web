using Microsoft.AspNetCore.Http;
using Microsoft.Playwright;
using SmoothNanners.Web.Constants;
using System.Text.RegularExpressions;

namespace SmoothNanners.Web.Tests.E2E.Pages;

internal sealed partial class IndexTests : TestBase
{
    [Test]
    public async Task Index_Loads_Success()
    {
        var response = await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));
        await Assert.That(response!.Status).IsEqualTo(StatusCodes.Status200OK);
    }

    [Test]
    public async Task Index_No_Console_Errors()
    {
        var indexPage = GetPath(Routes.Pages.Index.Get());

        var consoleErrors = new List<string>();
        Page.Console += (_, e) =>
        {
            if (e.Type == "error")
            {
                consoleErrors.Add(e.Text);
            }
        };

        await Page.GotoAsync(indexPage);
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        await Assert.That(consoleErrors).IsEmpty();
    }

    [Test]
    public async Task Index_Title_Is_Correct()
    {
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));

        var title = await Page.TitleAsync();
        await Assert.That(title).IsEqualTo(AppConstants.SiteName);
    }

    [Test]
    public async Task Index_Meta_Description_Is_Correct()
    {
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));

        var description = await Page.Locator("meta[name=\"description\"]").GetAttributeAsync("content");
        await Assert.That(description).IsEqualTo(AppConstants.SiteDescription);
    }

    [Test]
    public async Task Index_Meta_Color_Scheme_Is_Dark()
    {
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));

        var colorScheme = await Page.Locator("meta[name=\"color-scheme\"]").GetAttributeAsync("content");
        await Assert.That(colorScheme).IsEqualTo("dark");
    }

    [Test]
    public async Task Index_Bio_Section_Renders()
    {
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));

        var bio = Page.Locator("#bio");
        await Assert.That(await bio.CountAsync()).IsEqualTo(1);
        await bio.Locator("img").WaitForAsync();
    }

    [Test]
    public async Task Index_Avatar_Image_Loading_Attributes()
    {
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));

        var img = Page.Locator("#bio img");

        var src = await img.GetAttributeAsync("src");
        await Assert.That(src).Contains("avatar.webp");
        await Assert.That(src).Contains("v=");

        var loading = await img.GetAttributeAsync("loading");
        await Assert.That(loading).IsNull();

        var decoding = await img.GetAttributeAsync("decoding");
        await Assert.That(decoding).IsEqualTo("async");

        var alt = await img.GetAttributeAsync("alt");
        await Assert.That(alt).IsEqualTo(AppConstants.SiteName);
    }

    [Test]
    public async Task Index_Portal_Cards_Render()
    {
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        var cards = Page.Locator(".portal-card");
        await Assert.That(await cards.CountAsync()).IsEqualTo(4);
    }

    [Test]
    public async Task Index_Portal_Links_Have_Correct_Attributes()
    {
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));

        var links = await Page.Locator(".portal-card > ul > li > a").AllAsync();
        await Assert.That(links).IsNotEmpty();

        foreach (var link in links)
        {
            var href = await link.GetAttributeAsync("href");
            await Assert.That(href).IsNotNull().And.Matches(@"\S");
            await Assert.That(await link.InnerTextAsync()).IsNotNull().And.Matches(@"\S");

            var isEmail = href.StartsWith("mailto:", StringComparison.OrdinalIgnoreCase);
            await Assert.That(await link.GetAttributeAsync("target")).IsEqualTo(isEmail ? null : "_blank");
            await Assert.That(await link.GetAttributeAsync("rel")).IsEqualTo(isEmail ? null : "external noreferrer");
        }

        await Assert.That(await Page.Locator(".portal-card a[href^=\"mailto:\"]").CountAsync()).IsEqualTo(1);
    }

    [Test]
    public async Task Index_YouTube_Embeds_With_JS_Shows_Featured_Heading()
    {
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        var featuredHeading = Page.Locator("h3:has-text(\"Featured\")");
        await Assert.That(await featuredHeading.CountAsync()).IsEqualTo(1);

        var headingText = await featuredHeading.InnerTextAsync();
        await Assert.That(headingText).Contains("Featured");
    }

    [Test]
    public async Task Index_YouTube_Embeds_With_JS_Thumbnails_Display()
    {
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        var thumbnails = Page.Locator(".youtube-thumbnail");
        await Assert.That(await thumbnails.CountAsync()).IsEqualTo(2);
    }

    [Test]
    [Property(DisableJavaScript, "true")]
    public async Task Index_YouTube_Embeds_No_JS_Thumbnails_Visible_No_Iframes()
    {
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        var thumbnails = Page.Locator(".youtube-thumbnail");
        await Assert.That(await thumbnails.CountAsync()).IsEqualTo(2);

        var iframes = Page.Locator(".youtube-embeds iframe");
        await Assert.That(await iframes.CountAsync()).IsEqualTo(0);

        var playButtons = Page.Locator(".youtube-thumbnail a[aria-label=\"Play YouTube video\"]");
        await Assert.That(await playButtons.CountAsync()).IsEqualTo(2);
        await Assert.That(await playButtons.Nth(0).GetAttributeAsync("role")).IsNull();
    }

    [Test]
    public async Task Index_YouTube_Embeds_With_JS_Space_Activates_Button_Role()
    {
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        var firstPlayButton = Page.Locator(".youtube-thumbnail a[aria-label=\"Play YouTube video\"]").Nth(0);
        await Assert.That(await firstPlayButton.GetAttributeAsync("role")).IsEqualTo("button");

        await firstPlayButton.FocusAsync();
        await Page.Keyboard.PressAsync("Space");

        var iframe = Page.Locator(".youtube-embeds iframe");
        await iframe.WaitForAsync();
        await Assert.That(await iframe.CountAsync()).IsEqualTo(1);
    }

    [Test]
    public async Task Index_YouTube_Embeds_With_JS_Click_First_Video_Shows_Iframe()
    {
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        var thumbnails = Page.Locator(".youtube-thumbnail");
        var firstPlayButton = thumbnails.Nth(0).Locator("a[aria-label=\"Play YouTube video\"]");
        var firstVideoId = await GetYouTubeVideoIdAsync(firstPlayButton);

        await firstPlayButton.ClickAsync();
        await Page.Locator(".youtube-embeds iframe").WaitForAsync();

        await Assert.That(await Page.Locator(".youtube-embeds iframe").CountAsync()).IsEqualTo(1);

        var src = await Page.Locator(".youtube-embeds iframe").Nth(0).GetAttributeAsync("src");
        await Assert.That(src).Contains(firstVideoId);
    }

    [Test]
    public async Task Index_YouTube_Embeds_With_JS_Click_Switches_Iframes()
    {
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        var thumbnails = Page.Locator(".youtube-thumbnail");
        var firstPlayButton = thumbnails.Nth(0).Locator("a[aria-label=\"Play YouTube video\"]");
        var secondPlayButton = thumbnails.Nth(1).Locator("a[aria-label=\"Play YouTube video\"]");
        var firstVideoId = await GetYouTubeVideoIdAsync(firstPlayButton);
        var secondVideoId = await GetYouTubeVideoIdAsync(secondPlayButton);

        // Act - click first video
        await firstPlayButton.ClickAsync();
        await Page.Locator(".youtube-embeds iframe").WaitForAsync();

        // Assert - first iframe is shown
        var firstSrc = await Page.Locator(".youtube-embeds iframe").Nth(0).GetAttributeAsync("src");
        await Assert.That(firstSrc).Contains(firstVideoId);

        // Act - click second video
        await secondPlayButton.ClickAsync();
        await Page.Locator(".youtube-embeds iframe").WaitForAsync();

        // Assert - second iframe is shown
        var currentSrc = await Page.Locator(".youtube-embeds iframe").Nth(0).GetAttributeAsync("src");
        await Assert.That(currentSrc).Contains(secondVideoId);
    }

    [Test]
    public async Task Index_YouTube_Embeds_With_JS_Only_One_Iframe_Shown_At_Once()
    {
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        var thumbnails = Page.Locator(".youtube-thumbnail");
        var firstPlayButton = thumbnails.Nth(0).Locator("a[aria-label=\"Play YouTube video\"]");
        var secondPlayButton = thumbnails.Nth(1).Locator("a[aria-label=\"Play YouTube video\"]");

        // Act - click first video
        await firstPlayButton.ClickAsync();
        await Page.Locator(".youtube-embeds iframe").WaitForAsync();
        await Assert.That(await Page.Locator(".youtube-embeds iframe").CountAsync()).IsEqualTo(1);

        // Act - click second video
        await secondPlayButton.ClickAsync();
        await Page.Locator(".youtube-embeds iframe").WaitForAsync();
        await Assert.That(await Page.Locator(".youtube-embeds iframe").CountAsync()).IsEqualTo(1);
    }

    [Test]
    public async Task Index_Youtube_Embeds_Click_Second_Video_Hides_First_Iframe()
    {
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        var thumbnails = Page.Locator(".youtube-thumbnail");
        var firstPlayButton = thumbnails.Nth(0).Locator("a[aria-label=\"Play YouTube video\"]");
        var secondPlayButton = thumbnails.Nth(1).Locator("a[aria-label=\"Play YouTube video\"]");
        var firstVideoId = await GetYouTubeVideoIdAsync(firstPlayButton);
        var secondVideoId = await GetYouTubeVideoIdAsync(secondPlayButton);

        // Act - click first video
        await firstPlayButton.ClickAsync();
        await Page.Locator(".youtube-embeds iframe").WaitForAsync();

        // Assert - first iframe is shown
        await Assert.That(await Page.Locator(".youtube-embeds iframe").CountAsync()).IsEqualTo(1);
        var firstSrc = await Page.Locator(".youtube-embeds iframe").Nth(0).GetAttributeAsync("src");
        await Assert.That(firstSrc).Contains(firstVideoId);

        // Act - click second video
        await secondPlayButton.ClickAsync();
        await Page.Locator(".youtube-embeds iframe").WaitForAsync();

        // Assert - first iframe is hidden, second iframe is shown
        await Assert.That(await Page.Locator(".youtube-embeds iframe").CountAsync()).IsEqualTo(1);
        var secondSrc = await Page.Locator(".youtube-embeds iframe").Nth(0).GetAttributeAsync("src");
        await Assert.That(secondSrc).Contains(secondVideoId);
    }

    [Test]
    public async Task Index_Portal_Cards_Links_Are_List_Items()
    {
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));

        foreach (var card in await Page.Locator(".portal-card").AllAsync())
        {
            var listChildren = await card.Locator("> ul > *").AllAsync();
            await Assert.That(listChildren).IsNotEmpty();

            foreach (var child in listChildren)
            {
                await Assert.That(await child.EvaluateAsync<string>("e => e.tagName")).IsEqualTo("LI");
                await Assert.That(await child.Locator("> a").CountAsync()).IsEqualTo(1);
            }
        }
    }

    [Test]
    public async Task Index_YouTube_Links_Have_Distinct_Accessible_Names_With_Card_Heading()
    {
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));

        var links = Page.Locator(".portal-card a[href^=\"https://www.youtube.com/channel/\"]");
        await Assert.That(await links.CountAsync()).IsEqualTo(3);

        foreach (var heading in new[] { "Gaming", "Music", "Programming" })
        {
            // GetByRole matches on the computed accessible name.
            var link = Page.GetByRole(AriaRole.Link, new() { Name = $"YouTube {heading}", Exact = true });
            await Assert.That(await link.CountAsync()).IsEqualTo(1);

            var card = Page.Locator(".portal-card", new() { Has = Page.GetByRole(AriaRole.Heading, new() { Name = heading }) });
            await Assert.That(await card.Locator(link).CountAsync()).IsEqualTo(1);
        }
    }

    [Test]
    public async Task Index_YouTube_Embeds_With_JS_Click_Moves_Focus_To_Iframe()
    {
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        await Page.Locator(".youtube-thumbnail a[aria-label=\"Play YouTube video\"]").Nth(0).ClickAsync();
        var iframe = Page.Locator(".youtube-embeds iframe");
        await iframe.WaitForAsync();

        await Assertions.Expect(iframe).ToBeFocusedAsync();
    }

    [Test]
    public async Task Index_YouTube_Embeds_With_JS_Click_Iframe_Uses_Nocookie_Domain()
    {
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        await Page.Locator(".youtube-thumbnail a[aria-label=\"Play YouTube video\"]").Nth(0).ClickAsync();
        var iframe = Page.Locator(".youtube-embeds iframe");
        await iframe.WaitForAsync();

        var src = await iframe.GetAttributeAsync("src");
        await Assert.That(src).StartsWith("https://www.youtube-nocookie.com/embed/");
        await Assert.That(src).EndsWith("?autoplay=1");
    }

    private static async Task<string> GetYouTubeVideoIdAsync(ILocator playButton)
    {
        var href = await Assert.That(await playButton.GetAttributeAsync("href")).IsNotNull();
        var videoId = YouTubeVideoIdRegex().Match(href).Groups[1].Value;
        await Assert.That(videoId).IsNotEmpty();
        return videoId;
    }

    [GeneratedRegex("v=([a-zA-Z0-9_-]+)")]
    private static partial Regex YouTubeVideoIdRegex();
}
