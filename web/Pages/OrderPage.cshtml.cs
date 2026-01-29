using Microsoft.AspNetCore.Mvc.RazorPages;

namespace web.Pages;

public class OrderPageModel(ILogger<OrderPageModel> logger) : PageModel
{
    private readonly ILogger<OrderPageModel> _logger = logger;
    
    public void OnGet()
    {
        
    }
}