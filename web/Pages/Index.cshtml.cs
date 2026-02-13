using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace web.Pages;

public class IndexModel(ILogger<IndexModel> logger) : PageModel
{
    public void OnGet()
    {
        logger.LogTrace("TRACE test");
        logger.LogDebug("DEBUG test");
        logger.LogInformation("INFO test");
        logger.LogWarning("WARN test");
        logger.LogError("ERROR test");
    }
}