using Blazicons;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Razor.TagHelpers;
using TechGems.StaticComponents;

namespace SmoothNanners.Web.Components.Portal;

/// <summary>
/// Renders a themed card containing a heading, a list of links, and optional extra content.
/// </summary>
public sealed class PortalCard : StaticComponent
{
    /// <summary>
    /// Content that isn't a list of links, rendered after the list.
    /// </summary>
    public const string ExtrasSlot = "extras";

    private const string CurrentItemKey = "PortalCard.Current";

    /// <summary>
    /// Gets or sets the decorative icon displayed beside the card heading.
    /// </summary>
    public SvgIcon HeadingIcon { get; set; } = null!;

    /// <summary>
    /// Gets or sets the card heading text.
    /// </summary>
    public string HeadingText { get; set; } = null!;

    /// <summary>
    /// Gets or sets the card's accent colour.
    /// </summary>
    public PortalCardAccent Accent { get; set; }

    /// <summary>
    /// Heading of the card being rendered. Child components render in partial views, where
    /// <see cref="TagHelperContext.Items"/> doesn't reach, so the card is shared through the request instead.
    /// Cards don't nest, so at most one is current.
    /// </summary>
    /// <param name="viewContext">The view context of the child component.</param>
    /// <returns>The heading text, or <see langword="null"/> outside a card.</returns>
    public static string? GetCurrentHeadingText(ViewContext viewContext)
    {
        return (viewContext.HttpContext.Items[CurrentItemKey] as PortalCard)?.HeadingText;
    }

    /// <summary>
    /// Renders the card while making its heading available to child components.
    /// </summary>
    /// <param name="context">The context for the current tag helper.</param>
    /// <param name="output">The output containing the rendered card.</param>
    /// <returns>A task representing the asynchronous rendering operation.</returns>
    public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
    {
        var items = ViewContext!.HttpContext.Items;
        items[CurrentItemKey] = this;
        await base.ProcessAsync(context, output);
        items.Remove(CurrentItemKey);
    }
}

/// <summary>
/// Defines the available accent colours for portal cards.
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
    Cyan
}
