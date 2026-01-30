using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Core.Services;
using Data.Models;

namespace web.Pages;

public class ImportMenuModel(ILogger<ImportMenuModel> logger, IExcelDishesParser parser) : PageModel
{
    private readonly ILogger<ImportMenuModel> _logger = logger;
    private readonly IExcelDishesParser _parser = parser;
    
    [BindProperty]
    public IFormFile? ExcelFile { get; set; }

    public List<string> Messages { get; private set; } = [];
    public IReadOnlyList<Dish>? Dishes { get; private set; }

    public IActionResult OnPost()
    {
        if (ExcelFile == null || ExcelFile.Length == 0)
        {
            Messages.Add("Файл не выбран");
            return Page();
        }

        try
        {
            using var stream = ExcelFile.OpenReadStream();
            Dishes = _parser.Parse(stream);
        }
        catch (ExcelDataReader.Exceptions.HeaderException)
        {
            Messages.Add("Не файл exel (.xls,.xlsx)");
            return Page();
        }
        catch (ExcelDataReader.Exceptions.InvalidPasswordException)
        {
            Messages.Add("Файл защищен паролем, уберите парольную защиту");
            return Page();
        }
        catch (Exception e)
        {
            Messages.Add(e.GetType().Name + ": " + e.Message);
            return Page();
        }

        Messages.Add($"Файл обработан. Найдено блюд: {Dishes.Count}");
        
        return Page();
    }
    
    public void OnGet() {}
}