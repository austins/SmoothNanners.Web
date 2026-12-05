using Blazicons;
using Microsoft.AspNetCore.Razor.TagHelpers;
using TechGems.StaticComponents;

namespace SmoothNanners.Web.Components;

/// <summary>
/// Renders a decorative SVG icon.
/// </summary>
[HtmlTargetElement("icon", TagStructure = TagStructure.WithoutEndTag)]
public sealed class Icon : StaticNode
{
    /// <summary>
    /// Gets or sets the SVG icon to render.
    /// </summary>
    public SvgIcon SvgIcon { get; set; } = null!;
}
