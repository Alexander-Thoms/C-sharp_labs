using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Razor_Lab.Pages;

public class PrivacyModel : PageModel
{
    public string? CurrentTime {
        get => DateTime.Now.ToString("MMM dd, yyyy @ hh:mm:ss tt");
        
    }
    public void OnGet()
    {
    }
}

