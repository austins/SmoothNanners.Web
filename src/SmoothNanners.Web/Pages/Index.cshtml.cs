using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SmoothNanners.Web.Pages;

/// <summary>
/// Handles requests for the home page.
/// </summary>
public sealed class Index : PageModel
{
    /// <summary>
    /// Renders the home page for a GET request.
    /// </summary>
    /// <returns>The result that renders the page.</returns>
    public IActionResult OnGet()
    {
        return Page();
    }
}
