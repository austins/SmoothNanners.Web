using Blazicons;

namespace SmoothNanners.Web.Pages;

/// <summary>
/// A themed group of links with optional featured videos.
/// </summary>
/// <param name="HeadingIcon">The decorative icon beside the heading.</param>
/// <param name="HeadingText">The card heading.</param>
/// <param name="Accent">The accent color.</param>
/// <param name="Links">The links in display order.</param>
/// <param name="VideoIds">Featured YouTube video IDs, if any.</param>
public sealed record PortalCard(
    SvgIcon HeadingIcon,
    string HeadingText,
    PortalCardAccent Accent,
    IReadOnlyList<PortalLink> Links,
    IReadOnlyList<string>? VideoIds = null);

/// <summary>
/// Defines the available accent colors for portal cards.
/// </summary>
public enum PortalCardAccent
{
    /// <summary>
    /// The tangerine accent.
    /// </summary>
    Tangerine,

    /// <summary>
    /// The purple accent.
    /// </summary>
    Purple,

    /// <summary>
    /// The yellow accent.
    /// </summary>
    Yellow,

    /// <summary>
    /// The cyan accent.
    /// </summary>
    Cyan,
}

/// <summary>
/// A portal link whose accessible name can include the card heading.
/// </summary>
/// <param name="Icon">The decorative icon beside the link.</param>
/// <param name="Label">The visible link text.</param>
/// <param name="Href">The link destination.</param>
/// <param name="AppendCardHeading">Whether to include the heading in the accessible name.</param>
public sealed record PortalLink(SvgIcon Icon, string Label, string Href, bool AppendCardHeading = false)
{
    /// <summary>
    /// Creates a channel link distinguished from other YouTube links by its card heading.
    /// </summary>
    /// <param name="channelId">The YouTube channel identifier.</param>
    /// <returns>The channel link.</returns>
    public static PortalLink YouTube(string channelId)
    {
        return new PortalLink(Ionicon.LogoYoutube, "YouTube", $"https://www.youtube.com/channel/{channelId}", true);
    }
}
