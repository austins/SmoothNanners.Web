using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SmoothNanners.Web.Pages;

/// <summary>
/// Handles requests for the not-found page.
/// </summary>
public sealed class NotFound : PageModel
{
    /// <summary>
    /// Renders the not-found page for a GET request.
    /// </summary>
    /// <returns>The result that renders the page.</returns>
    public IActionResult OnGet()
    {
        return Page();
    }
}
