using TechGems.StaticComponents;

namespace SmoothNanners.Web.Components.Portal;

/// <summary>
/// Renders a website portal link labelled by its child content.
/// </summary>
public sealed class WebsiteLink : StaticComponent
{
    /// <summary>
    /// Gets or sets the website's destination URL.
    /// </summary>
    public string Href { get; set; } = null!;
}
