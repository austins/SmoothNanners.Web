using Microsoft.AspNetCore.Razor.TagHelpers;
using TechGems.StaticComponents;

namespace SmoothNanners.Web.Components.Portal;

/// <summary>
/// Renders featured YouTube video links that become embedded players when activated with JavaScript enabled.
/// </summary>
[HtmlTargetElement("youtube-embeds", TagStructure = TagStructure.WithoutEndTag)]
public sealed class YouTubeEmbeds : StaticNode
{
    /// <summary>
    /// Gets or sets the YouTube video identifiers to display in order.
    /// </summary>
    public IReadOnlyList<string> VideoIds { get; set; } = [];
}
