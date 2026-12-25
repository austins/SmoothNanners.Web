using Microsoft.AspNetCore.Http;
using SmoothNanners.Web.Constants;
using System.Text.RegularExpressions;

namespace SmoothNanners.Web.Tests.E2E.Pages;

internal sealed partial class IndexTests : TestBase
{
    [Test]
    public async Task Index_Loads_Success()
    {
        // Act
        var response = await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));

        // Assert
        await Assert.That(response!.Status).IsEqualTo(StatusCodes.Status200OK);
    }

    [Test]
    public async Task Index_No_Console_Errors()
    {
        // Arrange
        var indexPage = GetPath(Routes.Pages.Index.Get());

        var consoleErrors = new List<string>();

        Page.Console += (_, e) =>
        {
            if (e.Type == "error")
            {
                consoleErrors.Add(e.Text);
            }
        };

        // Act
        await Page.GotoAsync(indexPage);
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // Assert
        await Assert.That(consoleErrors).IsEmpty();
    }

    [Test]
    public async Task Index_Title_Is_Correct()
    {
        // Act
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));

        // Assert
        await Expect(Page).ToHaveTitleAsync(AppConstants.SiteName);
    }

    [Test]
    public async Task Index_Meta_Description_Is_Correct()
    {
        // Act
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));

        // Assert
        await Expect(Page.Locator("meta[name=\"description\"]")).ToHaveAttributeAsync("content", AppConstants.SiteDescription);
    }

    [Test]
    public async Task Index_Meta_Color_Scheme_Is_Dark()
    {
        // Act
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));

        // Assert
        await Expect(Page.Locator("meta[name=\"color-scheme\"]")).ToHaveAttributeAsync("content", "dark");
    }

    [Test]
    public async Task Index_Bio_Section_Renders()
    {
        // Act
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));

        // Assert
        var bio = Page.Locator("#bio");
        await Expect(bio).ToHaveCountAsync(1);
        await Expect(bio.Locator("img")).ToBeVisibleAsync();
    }

    [Test]
    public async Task Index_Avatar_Image_Loading_Attributes()
    {
        // Act
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));

        // Assert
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
        // Act
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));

        // Assert
        var cards = Page.Locator(".portal-card");
        await Expect(cards).ToHaveCountAsync(4);
    }

    [Test]
    public async Task Index_Portal_Cards_Use_Explicit_Accents_And_Video_Layout()
    {
        // Act
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));

        // Assert
        await Expect(Page.Locator(".portal-card.purple > h2")).ToHaveTextAsync("Gaming");
        await Expect(Page.Locator(".portal-card.cyan > h2")).ToHaveTextAsync("Programming");
        await Expect(Page.Locator(".portal-card.tangerine > h2")).ToHaveTextAsync("Socials");
        await Expect(Page.Locator(".portal-card.amber > h2")).ToHaveTextAsync("Music");
        await Expect(Page.Locator(".portal-card.has-videos")).ToHaveCountAsync(1);
        await Expect(Page.Locator(".portal-card.amber.has-videos > .extras")).ToBeVisibleAsync();
    }

    [Test]
    public async Task Index_Portal_Links_Have_Correct_Attributes()
    {
        // Act
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));

        // Assert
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
        // Act
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));

        // Assert
        await Expect(Page.Locator(".has-videos h3")).ToHaveTextAsync("Featured Videos", new() { UseInnerText = true });
    }

    [Test]
    public async Task Index_YouTube_Embeds_With_JS_Thumbnails_Display()
    {
        // Act
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));

        // Assert
        var thumbnails = Page.Locator(".youtube-thumbnail");
        await Expect(thumbnails).ToHaveCountAsync(2);
    }

    [Test]
    [Property(DisableJavaScript, "true")]
    public async Task Index_YouTube_Embeds_No_JS_Thumbnails_Visible_No_Iframes()
    {
        // Act
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));

        // Assert
        var thumbnails = Page.Locator(".youtube-thumbnail");
        await Expect(thumbnails).ToHaveCountAsync(2);

        var iframes = Page.Locator(".youtube-embeds iframe");
        await Expect(iframes).ToHaveCountAsync(0);

        var playButtons = Page.Locator(".youtube-thumbnail a");
        await Expect(playButtons).ToHaveCountAsync(2);
        await Expect(playButtons.And(Page.Locator("[role]"))).ToHaveCountAsync(0);

        foreach (var title in new[] { "Music video 1", "Music video 2" })
        {
            await Expect(Page.GetByRole(AriaRole.Link, new() { Name = $"Play {title} on YouTube", Exact = true })).ToHaveCountAsync(1);
        }
    }

    [Test]
    public async Task Index_YouTube_Embeds_With_JS_Space_Activates_Button_Role()
    {
        // Arrange
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));

        var firstPlayButton = Page.Locator(".youtube-thumbnail a").First;
        await Expect(firstPlayButton).ToHaveAttributeAsync("role", "button");

        // Act
        await firstPlayButton.FocusAsync();
        await Page.Keyboard.PressAsync("Space");

        // Assert
        var iframe = Page.Locator(".youtube-embeds iframe");
        await Expect(iframe).ToBeVisibleAsync();
        await Expect(iframe).ToHaveCountAsync(1);
    }

    [Test]
    public async Task Index_YouTube_Embeds_With_JS_Click_First_Video_Shows_Iframe()
    {
        // Arrange
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));

        var firstPlayButton = GetYouTubePlayButton(0);
        var firstVideoId = await GetYouTubeVideoIdAsync(firstPlayButton);

        // Act
        await firstPlayButton.ClickAsync();

        // Assert
        var iframe = Page.Locator(".youtube-embeds iframe");
        await Expect(iframe).ToHaveAttributeAsync("src", YouTubeEmbedVideoIdPattern(firstVideoId));
        await Expect(iframe).ToBeVisibleAsync();
        await Expect(iframe).ToHaveCountAsync(1);
    }

    [Test]
    public async Task Index_YouTube_Embeds_With_JS_Click_Switches_Iframes()
    {
        // Arrange
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));

        var firstPlayButton = GetYouTubePlayButton(0);
        var secondPlayButton = GetYouTubePlayButton(1);
        var firstVideoId = await GetYouTubeVideoIdAsync(firstPlayButton);
        var secondVideoId = await GetYouTubeVideoIdAsync(secondPlayButton);
        var iframe = Page.Locator(".youtube-embeds iframe");

        // Act
        await firstPlayButton.ClickAsync();

        // Assert
        await Expect(iframe).ToHaveAttributeAsync("src", YouTubeEmbedVideoIdPattern(firstVideoId));
        await Expect(iframe).ToBeVisibleAsync();

        // Act
        await secondPlayButton.ClickAsync();

        // Assert
        await Expect(iframe).ToHaveAttributeAsync("src", YouTubeEmbedVideoIdPattern(secondVideoId));
        await Expect(iframe).ToBeVisibleAsync();
    }

    [Test]
    public async Task Index_YouTube_Embeds_With_JS_Only_One_Iframe_Shown_At_Once()
    {
        // Arrange
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));

        var firstPlayButton = GetYouTubePlayButton(0);
        var secondPlayButton = GetYouTubePlayButton(1);
        var secondVideoId = await GetYouTubeVideoIdAsync(secondPlayButton);
        var iframe = Page.Locator(".youtube-embeds iframe");

        // Act
        await firstPlayButton.ClickAsync();

        // Assert
        await Expect(iframe).ToBeVisibleAsync();
        await Expect(iframe).ToHaveCountAsync(1);

        // Act
        await secondPlayButton.ClickAsync();

        // Assert
        await Expect(iframe).ToHaveAttributeAsync("src", YouTubeEmbedVideoIdPattern(secondVideoId));
        await Expect(iframe).ToBeVisibleAsync();
        await Expect(iframe).ToHaveCountAsync(1);
    }

    [Test]
    public async Task Index_Youtube_Embeds_Click_Second_Video_Hides_First_Iframe()
    {
        // Arrange
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));

        var firstPlayButton = GetYouTubePlayButton(0);
        var secondPlayButton = GetYouTubePlayButton(1);
        var firstVideoId = await GetYouTubeVideoIdAsync(firstPlayButton);
        var secondVideoId = await GetYouTubeVideoIdAsync(secondPlayButton);
        var iframe = Page.Locator(".youtube-embeds iframe");

        // Act
        await firstPlayButton.ClickAsync();

        // Assert
        await Expect(iframe).ToHaveAttributeAsync("src", YouTubeEmbedVideoIdPattern(firstVideoId));
        await Expect(iframe).ToBeVisibleAsync();
        await Expect(iframe).ToHaveCountAsync(1);

        // Act
        await secondPlayButton.ClickAsync();

        // Assert
        await Expect(iframe).ToHaveAttributeAsync("src", YouTubeEmbedVideoIdPattern(secondVideoId));
        await Expect(iframe).ToBeVisibleAsync();
        await Expect(iframe).ToHaveCountAsync(1);
    }

    [Test]
    public async Task Index_Portal_Cards_Links_Are_List_Items()
    {
        // Act
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));

        // Assert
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
        // Act
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));

        // Assert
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
        // Arrange
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));

        // Act
        await GetYouTubePlayButton(0).ClickAsync();
        var iframe = Page.Locator(".youtube-embeds iframe");

        // Assert
        await Expect(iframe).ToBeFocusedAsync();
    }

    [Test]
    public async Task Index_YouTube_Embeds_With_JS_Click_Iframe_Uses_Nocookie_Domain()
    {
        // Arrange
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));

        // Act
        await GetYouTubePlayButton(0).ClickAsync();
        var iframe = Page.Locator(".youtube-embeds iframe");

        // Assert
        await Expect(iframe).ToBeVisibleAsync();
        await Expect(iframe).ToHaveAttributeAsync("src", YouTubeNocookieSourceRegex());
    }

    [Test]
    [Arguments("Music video 1")]
    [Arguments("Music video 2")]
    public async Task Index_YouTube_Embeds_With_JS_Have_Distinct_Names_And_Iframe_Titles(string title)
    {
        // Arrange
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));

        var playButton = Page.GetByRole(AriaRole.Button, new() { Name = $"Play {title} on YouTube", Exact = true });
        await Expect(playButton).ToHaveCountAsync(1);

        // Act
        await playButton.ClickAsync();

        // Assert
        var iframe = Page.Locator(".youtube-embeds iframe");
        await Expect(iframe).ToBeVisibleAsync();
        await Expect(iframe).ToHaveAttributeAsync("title", title);
    }

    [Test]
    [Arguments(320)]
    [Arguments(832)]
    public async Task Index_Enlarged_Root_Font_Has_No_Horizontal_Overflow(int width)
    {
        // Arrange
        await Page.SetViewportSizeAsync(width, 1000);
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));

        // Act
        await Page.AddStyleTagAsync(new() { Content = "html { font-size: 32px !important; }" });

        // Assert
        await Expect(Page.Locator("html")).ToHaveCSSAsync("font-size", "32px");

        var scrollWidth = await Page.EvaluateAsync<int>("document.documentElement.scrollWidth");
        await Assert.That(scrollWidth).IsLessThanOrEqualTo(width);
    }

    [Test]
    [Arguments(320)]
    [Arguments(832)]
    [Arguments(1440)]
    public async Task Index_Active_YouTube_Iframes_Meet_Minimum_Dimensions(int width)
    {
        // Arrange
        await Page.SetViewportSizeAsync(width, 1000);
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));

        for (var index = 0; index < 2; index++)
        {
            // Act
            await GetYouTubePlayButton(index).ClickAsync();

            // Assert
            var iframe = Page.Locator(".youtube-embeds iframe");
            await Expect(iframe).ToBeVisibleAsync();
            var bounds = await Assert.That(await iframe.BoundingBoxAsync()).IsNotNull();
            await Assert.That(bounds.Width).IsGreaterThanOrEqualTo(200);
            await Assert.That(bounds.Height).IsGreaterThanOrEqualTo(200);
        }
    }

    [Test]
    [Arguments(Contrast.More, ForcedColors.None)]
    [Arguments(Contrast.NoPreference, ForcedColors.Active)]
    public async Task Index_Contrast_Preferences_Disable_Background_Images_And_Header_Shadow(
        Contrast contrast,
        ForcedColors forcedColors)
    {
        // Arrange
        await Page.EmulateMediaAsync(new() { Contrast = contrast, ForcedColors = forcedColors });

        // Act
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));

        // Assert
        await Expect(Page.Locator("body")).ToHaveCSSAsync("background-image", "none");
        var beforeBackground = await Page.EvaluateAsync<string>("getComputedStyle(document.body, '::before').backgroundImage");
        await Assert.That(beforeBackground).IsEqualTo("none");
        await Expect(Page.GetByRole(AriaRole.Banner)).ToHaveCSSAsync("filter", "none");
    }

    [Test]
    [Arguments("hover")]
    [Arguments("focus")]
    public async Task Index_High_Contrast_Portal_Links_Have_No_Glow(string interaction)
    {
        // Arrange
        await Page.EmulateMediaAsync(new() { Contrast = Contrast.More });
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));
        var links = Page.Locator(".portal-card > ul > li > a");
        await Expect(links.First).ToBeVisibleAsync();

        foreach (var link in await links.AllAsync())
        {
            // Act
            if (interaction == "hover")
            {
                await link.HoverAsync();
            }
            else
            {
                await Page.Keyboard.PressAsync("Tab");
                await link.FocusAsync();
                await Expect(link).ToBeFocusedAsync();
            }

            // Assert
            await Expect(link).ToHaveCSSAsync("box-shadow", "none");
        }
    }

    [Test]
    [Arguments("rest")]
    [Arguments("hover")]
    [Arguments("focus")]
    public async Task Index_Forced_Colors_Video_Icons_Use_System_Colors(string interaction)
    {
        // Arrange
        await Page.EmulateMediaAsync(new() { ForcedColors = ForcedColors.Active });
        await Page.GotoAsync(GetPath(Routes.Pages.Index.Get()));

        var systemColors = await Page.EvaluateAsync<string[]>("""
            () => {
                const probe = document.createElement('span');
                probe.style.forcedColorAdjust = 'none';
                document.body.append(probe);
                const colors = ['Canvas', 'LinkText'].map(color => {
                    probe.style.color = color;
                    return getComputedStyle(probe).color;
                });
                probe.remove();
                return colors;
            }
            """);

        for (var index = 0; index < 2; index++)
        {
            var button = GetYouTubePlayButton(index);
            await Expect(button).ToBeVisibleAsync();

            // Act
            if (interaction == "hover")
            {
                await button.HoverAsync();
            }
            else if (interaction == "focus")
            {
                await Page.Keyboard.PressAsync("Tab");
                await button.FocusAsync();
                await Expect(button).ToBeFocusedAsync();
            }

            // Assert
            await Expect(button.Locator("svg > circle")).ToHaveCSSAsync("fill", systemColors[0]);
            await Expect(button.Locator("svg > path")).ToHaveCSSAsync("fill", systemColors[1]);
        }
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
        return Page.Locator(".youtube-thumbnail").Nth(index).GetByRole(AriaRole.Button);
    }
}
