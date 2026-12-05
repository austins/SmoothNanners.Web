using Blazicons;
using TechGems.StaticComponents;

namespace SmoothNanners.Web.Components.Portal;

/// <summary>
/// Renders a portal card list item with an icon and a link labelled by its child content.
/// </summary>
public sealed class PortalLink : StaticComponent
{
    /// <summary>
    /// Gets or sets the decorative icon displayed beside the link label.
    /// </summary>
    public SvgIcon Icon { get; set; } = null!;

    /// <summary>
    /// Gets or sets the link's destination URL.
    /// </summary>
    public string Href { get; set; } = null!;

    /// <summary>
    /// Appends the enclosing card's heading to the accessible name, to tell apart links that share a visible label.
    /// </summary>
    public bool AppendCardHeadingText { get; set; }

    /// <summary>
    /// Gets the enclosing card's heading text, or <see langword="null"/> outside a card.
    /// </summary>
    public string? CardHeadingText => PortalCard.GetCurrentHeadingText(ViewContext!);
}
