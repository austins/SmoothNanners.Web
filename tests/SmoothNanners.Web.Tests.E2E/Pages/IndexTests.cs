using Microsoft.AspNetCore.Http;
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

        await Expect(Page).ToHaveTitleAsync(AppConstants.SiteName);
    }

    [Test]
    public async Task Index_Meta_Description_Is_Correct()
    {
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));

        await Expect(Page.Locator("meta[name=\"description\"]")).ToHaveAttributeAsync("content", AppConstants.SiteDescription);
    }

    [Test]
    public async Task Index_Meta_Color_Scheme_Is_Dark()
    {
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));

        await Expect(Page.Locator("meta[name=\"color-scheme\"]")).ToHaveAttributeAsync("content", "dark");
    }

    [Test]
    public async Task Index_Bio_Section_Renders()
    {
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));

        var bio = Page.Locator("#bio");
        await Expect(bio).ToHaveCountAsync(1);
        await Expect(bio.Locator("img")).ToBeVisibleAsync();
    }

    [Test]
    public async Task Index_Avatar_Image_Loading_Attributes()
    {
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));

        var img = Page.Locator("#bio img");

        await Expect(img).ToHaveAttributeAsync("src", new Regex(@"avatar\.webp"));
        await Expect(img).ToHaveAttributeAsync("src", new Regex("v="));
        await Expect(img.And(Page.Locator("[loading]"))).ToHaveCountAsync(0);
        await Expect(img).ToHaveAttributeAsync("decoding", "async");
        await Expect(img).ToHaveAttributeAsync("alt", AppConstants.SiteName);
    }

    [Test]
    public async Task Index_Portal_Cards_Render()
    {
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));

        var cards = Page.Locator(".portal-card");
        await Expect(cards).ToHaveCountAsync(4);
    }

    [Test]
    public async Task Index_Portal_Links_Have_Correct_Attributes()
    {
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));

        var links = Page.Locator(".portal-card > ul > li > a");
        await Expect(links.First).ToBeAttachedAsync();

        foreach (var link in await links.AllAsync())
        {
            var href = await link.GetAttributeAsync("href");
            await Assert.That(href).IsNotNull().And.Matches(@"\S");
            await Expect(link).ToHaveTextAsync(new Regex(@"\S"), new() { UseInnerText = true });

            if (href.StartsWith("mailto:", StringComparison.OrdinalIgnoreCase))
            {
                await Expect(link.And(Page.Locator("[target], [rel]"))).ToHaveCountAsync(0);
            }
            else
            {
                await Expect(link).ToHaveAttributeAsync("target", "_blank");
                await Expect(link).ToHaveAttributeAsync("rel", "external noreferrer");
            }
        }

        await Expect(Page.Locator(".portal-card a[href^=\"mailto:\"]")).ToHaveCountAsync(1);
    }

    [Test]
    public async Task Index_YouTube_Embeds_With_JS_Shows_Featured_Heading()
    {
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));

        var featuredHeading = Page.Locator("h3:has-text(\"Featured\")");
        await Expect(featuredHeading).ToHaveCountAsync(1);
        await Expect(featuredHeading).ToContainTextAsync("Featured", new() { UseInnerText = true });
    }

    [Test]
    public async Task Index_YouTube_Embeds_With_JS_Thumbnails_Display()
    {
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));

        var thumbnails = Page.Locator(".youtube-thumbnail");
        await Expect(thumbnails).ToHaveCountAsync(2);
    }

    [Test]
    [Property(DisableJavaScript, "true")]
    public async Task Index_YouTube_Embeds_No_JS_Thumbnails_Visible_No_Iframes()
    {
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));

        var thumbnails = Page.Locator(".youtube-thumbnail");
        await Expect(thumbnails).ToHaveCountAsync(2);

        var iframes = Page.Locator(".youtube-embeds iframe");
        await Expect(iframes).ToHaveCountAsync(0);

        var playButtons = Page.Locator(".youtube-thumbnail a[aria-label=\"Play YouTube video\"]");
        await Expect(playButtons).ToHaveCountAsync(2);
        await Expect(playButtons.First.And(Page.Locator("[role]"))).ToHaveCountAsync(0);
    }

    [Test]
    public async Task Index_YouTube_Embeds_With_JS_Space_Activates_Button_Role()
    {
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));

        var firstPlayButton = Page.Locator(".youtube-thumbnail a[aria-label=\"Play YouTube video\"]").First;
        await Expect(firstPlayButton).ToHaveAttributeAsync("role", "button");

        await firstPlayButton.FocusAsync();
        await Page.Keyboard.PressAsync("Space");

        var iframe = Page.Locator(".youtube-embeds iframe");
        await Expect(iframe).ToBeVisibleAsync();
        await Expect(iframe).ToHaveCountAsync(1);
    }

    [Test]
    public async Task Index_YouTube_Embeds_With_JS_Click_First_Video_Shows_Iframe()
    {
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));

        var firstPlayButton = GetYouTubePlayButton(0);
        var firstVideoId = await GetYouTubeVideoIdAsync(firstPlayButton);

        await firstPlayButton.ClickAsync();

        var iframe = Page.Locator(".youtube-embeds iframe");
        await Expect(iframe).ToHaveAttributeAsync("src", YouTubeEmbedVideoIdPattern(firstVideoId));
        await Expect(iframe).ToBeVisibleAsync();
        await Expect(iframe).ToHaveCountAsync(1);
    }

    [Test]
    public async Task Index_YouTube_Embeds_With_JS_Click_Switches_Iframes()
    {
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));

        var firstPlayButton = GetYouTubePlayButton(0);
        var secondPlayButton = GetYouTubePlayButton(1);
        var firstVideoId = await GetYouTubeVideoIdAsync(firstPlayButton);
        var secondVideoId = await GetYouTubeVideoIdAsync(secondPlayButton);
        var iframe = Page.Locator(".youtube-embeds iframe");

        await firstPlayButton.ClickAsync();
        await Expect(iframe).ToHaveAttributeAsync("src", YouTubeEmbedVideoIdPattern(firstVideoId));
        await Expect(iframe).ToBeVisibleAsync();

        await secondPlayButton.ClickAsync();
        await Expect(iframe).ToHaveAttributeAsync("src", YouTubeEmbedVideoIdPattern(secondVideoId));
        await Expect(iframe).ToBeVisibleAsync();
    }

    [Test]
    public async Task Index_YouTube_Embeds_With_JS_Only_One_Iframe_Shown_At_Once()
    {
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));

        var firstPlayButton = GetYouTubePlayButton(0);
        var secondPlayButton = GetYouTubePlayButton(1);
        var secondVideoId = await GetYouTubeVideoIdAsync(secondPlayButton);
        var iframe = Page.Locator(".youtube-embeds iframe");

        await firstPlayButton.ClickAsync();
        await Expect(iframe).ToBeVisibleAsync();
        await Expect(iframe).ToHaveCountAsync(1);

        await secondPlayButton.ClickAsync();
        await Expect(iframe).ToHaveAttributeAsync("src", YouTubeEmbedVideoIdPattern(secondVideoId));
        await Expect(iframe).ToBeVisibleAsync();
        await Expect(iframe).ToHaveCountAsync(1);
    }

    [Test]
    public async Task Index_Youtube_Embeds_Click_Second_Video_Hides_First_Iframe()
    {
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));

        var firstPlayButton = GetYouTubePlayButton(0);
        var secondPlayButton = GetYouTubePlayButton(1);
        var firstVideoId = await GetYouTubeVideoIdAsync(firstPlayButton);
        var secondVideoId = await GetYouTubeVideoIdAsync(secondPlayButton);
        var iframe = Page.Locator(".youtube-embeds iframe");

        await firstPlayButton.ClickAsync();
        await Expect(iframe).ToHaveAttributeAsync("src", YouTubeEmbedVideoIdPattern(firstVideoId));
        await Expect(iframe).ToBeVisibleAsync();
        await Expect(iframe).ToHaveCountAsync(1);

        await secondPlayButton.ClickAsync();
        await Expect(iframe).ToHaveAttributeAsync("src", YouTubeEmbedVideoIdPattern(secondVideoId));
        await Expect(iframe).ToBeVisibleAsync();
        await Expect(iframe).ToHaveCountAsync(1);
    }

    [Test]
    public async Task Index_Portal_Cards_Links_Are_List_Items()
    {
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));

        foreach (var card in await Page.Locator(".portal-card").AllAsync())
        {
            var listItems = card.Locator("> ul > li");
            await Expect(listItems.First).ToBeAttachedAsync();
            await Expect(card.Locator("> ul > :not(li)")).ToHaveCountAsync(0);

            foreach (var item in await listItems.AllAsync())
            {
                await Expect(item.Locator("> a")).ToHaveCountAsync(1);
            }
        }
    }

    [Test]
    public async Task Index_YouTube_Links_Have_Distinct_Accessible_Names_With_Card_Heading()
    {
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));

        var links = Page.Locator(".portal-card a[href^=\"https://www.youtube.com/channel/\"]");
        await Expect(links).ToHaveCountAsync(3);

        foreach (var heading in new[] { "Gaming", "Music", "Programming" })
        {
            // GetByRole matches on the computed accessible name.
            var link = Page.GetByRole(AriaRole.Link, new() { Name = $"YouTube {heading}", Exact = true });
            await Expect(link).ToHaveCountAsync(1);

            var card = Page.Locator(".portal-card", new() { Has = Page.GetByRole(AriaRole.Heading, new() { Name = heading }) });
            await Expect(card.Locator(link)).ToHaveCountAsync(1);
        }
    }

    [Test]
    public async Task Index_YouTube_Embeds_With_JS_Click_Moves_Focus_To_Iframe()
    {
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));

        await GetYouTubePlayButton(0).ClickAsync();
        var iframe = Page.Locator(".youtube-embeds iframe");

        await Expect(iframe).ToBeFocusedAsync();
    }

    [Test]
    public async Task Index_YouTube_Embeds_With_JS_Click_Iframe_Uses_Nocookie_Domain()
    {
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));

        await GetYouTubePlayButton(0).ClickAsync();
        var iframe = Page.Locator(".youtube-embeds iframe");

        await Expect(iframe).ToBeVisibleAsync();
        await Expect(iframe).ToHaveAttributeAsync("src", YouTubeNocookieSourceRegex());
    }

    private static Regex YouTubeEmbedVideoIdPattern(string videoId)
    {
        return new Regex($"/{Regex.Escape(videoId)}(?:\\?|$)", RegexOptions.None, TimeSpan.FromSeconds(1));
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

    [GeneratedRegex(@"^https://www\.youtube-nocookie\.com/embed/.*\?autoplay=1$", RegexOptions.None, 1000)]
    private static partial Regex YouTubeNocookieSourceRegex();

    private ILocator GetYouTubePlayButton(int index)
    {
        return Page.Locator(".youtube-thumbnail").Nth(index).GetByRole(AriaRole.Button, new() { Name = "Play YouTube video", Exact = true });
    }
}
