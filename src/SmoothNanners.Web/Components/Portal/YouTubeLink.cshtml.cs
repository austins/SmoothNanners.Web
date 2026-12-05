using Microsoft.AspNetCore.Razor.TagHelpers;
using TechGems.StaticComponents;

namespace SmoothNanners.Web.Components.Portal;

/// <summary>
/// Renders a YouTube channel portal link.
/// </summary>
[HtmlTargetElement("youtube-link", TagStructure = TagStructure.WithoutEndTag)]
public sealed class YouTubeLink : StaticNode
{
    /// <summary>
    /// Gets or sets the YouTube channel identifier used in the link's destination URL.
    /// </summary>
    public string ChannelId { get; set; } = null!;
}
