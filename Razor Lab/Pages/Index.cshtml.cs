using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.SignalR;

namespace Razor_Lab.Pages;

public class IndexModel : PageModel
{
    public string? CurrentTime {
        get => DateTime.Now.ToString("MMM dd, yyyy @ hh:mm:ss tt");
        
    }
    public void OnGet()
    {

    }
}
