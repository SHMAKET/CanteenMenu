using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Core.Services;

namespace web.Pages;

public class ImportMenuModel(ILogger<ImportMenuModel> logger, IExcelDishesParser parser) : PageModel
{
    private readonly ILogger<ImportMenuModel> _logger = logger;
    private readonly IExcelDishesParser _parser = parser;
    
    [BindProperty]
    public IFormFile? ExcelFile { get; set; }

    public List<string> Messages { get; private set; } = [];

    public IActionResult OnPost()
    {
        if (ExcelFile == null || ExcelFile.Length == 0)
        {
            Messages.Add("Файл не выбран");
            return Page();
        }

        using var stream = ExcelFile.OpenReadStream();
        var meals = _parser.Parse(stream);

        Messages.Add($"Файл обработан. Найдено блюд: {meals.Count}");

        // для теста парсинга
        foreach (var meal in meals)
        {
            Messages.Add($"{meal.Name} — {meal.Price}");
        }

        return Page();
    }
    
    public void OnGet() {}
}