using System.Text.Json;
using Core.Dto;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Core.Interfaces;

namespace web.Pages;

public class ImportMenuModel(
    ILogger<ImportMenuModel> logger, 
    IExcelDishesParser parser,
    IMenuImportService menuImportService) : PageModel
{
    private readonly ILogger<ImportMenuModel> _logger = logger;
    private readonly IExcelDishesParser _parser = parser;
    private readonly IMenuImportService _menuImportService = menuImportService;
    private const string TempKey = "PreviewDishes";
    
    [BindProperty]
    public IFormFile? ExcelFile { get; set; }
    public List<string> Messages { get; private set; } = [];
    public IReadOnlyList<DishDto>? Dishes { get; private set; }

    public IActionResult OnPostPreview()
    {
        if (ExcelFile == null || ExcelFile.Length == 0)
        {
            Messages.Add("Файл не выбран");
            return Page();
        }

        try
        {
            using var stream = ExcelFile.OpenReadStream();
            var parsed = _parser.Parse(stream).ToList();

            TempData[TempKey] = JsonSerializer.Serialize(parsed);
            Dishes = parsed;
            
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
    
    public  async Task<IActionResult> OnPostConfirm()
    {
        if (!TempData.TryGetValue(TempKey, out var json))
        {
            Messages.Add("Нет данных для подтверждения");
            return Page();
        }

        Dishes = JsonSerializer.Deserialize<List<DishDto>>(json!.ToString()!)!;
        
        await _menuImportService.ImportAsync(Dishes);
        
        Messages.Add($"Подтверждено {Dishes.Count} блюд из меню на {Dishes[0].MenuDate.ToString("dd MMMM yyyyг. (dddd)")}");
        Dishes = null;

        return Page();
    }
    
    public void OnGet() {}
}