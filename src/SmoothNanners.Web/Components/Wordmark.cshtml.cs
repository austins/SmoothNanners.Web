using Microsoft.AspNetCore.Razor.TagHelpers;
using TechGems.StaticComponents;

namespace SmoothNanners.Web.Components;

/// <summary>
/// Renders the site's animated wordmark as a heading.
/// </summary>
[HtmlTargetElement("wordmark", TagStructure = TagStructure.WithoutEndTag)]
public sealed class Wordmark : StaticNode
{
    /// <summary>
    /// Gets or sets the text displayed in the wordmark and used as its accessible name.
    /// </summary>
    public string Text { get; set; } = null!;
}
