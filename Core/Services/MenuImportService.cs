using System.Text.RegularExpressions;
using Core.Interfaces;
using Core.Dto;
using Data;
using Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Core.Services;

public class MenuImportService(
    DatabaseContext db, 
    ILogger<MenuImportService> logger,
    IExcelDishesParser parser,
    IOptions<AppOptions> options) : IMenuImportService
{
    public async Task ImportAsync(IEnumerable<DishDto> dishes)
    {
        IEnumerable<DishDto> dishDtos = dishes.ToList();
        if (!dishDtos.Any())
            throw new InvalidOperationException("Dishes are empty");

        var menuDate = dishDtos.First().MenuDate;

        var menu = await db.Menus
            .Include(m => m.Dishes)
            .FirstOrDefaultAsync(m => m.MenuDate == menuDate);

        if (menu == null)
        {
            menu = new Menu
            {
                MenuDate = menuDate,
                Dishes = []
            };

            db.Menus.Add(menu);
        }
        else
        {
            db.Dishes.RemoveRange(menu.Dishes);
            menu.Dishes.Clear();
        }

        foreach (var dto in dishDtos)
        {
            menu.Dishes.Add(new Dish
            {
                Name = dto.Name,
                Price = dto.Price
            });
        }

        await db.SaveChangesAsync();
    }
    
    public async Task<bool> TryImportFromFileAsync(DateOnly date)
    {
        try
        {
            var filePath = FileFinder.FindFile($@"Меню\s*0?{date.Day}[.,\-_]0?{date.Month}[.,\-_]{date.Year}\.xlsx?$", 
                options.Value.MenuDirPath);
            
            if (filePath == null)
            {
                logger.LogInformation("No menu file found for date {Date}", date);
                return false;
            }

            logger.LogInformation("Found menu file: {FilePath}", filePath);

            await using var stream = File.OpenRead(filePath);
            var parsed = parser.Parse(stream).ToList();

            if (parsed.Count == 0)
            {
                logger.LogWarning("Parsed file {FilePath} contains no dishes", filePath);
                return false;
            }

            await ImportAsync(parsed);
            
            logger.LogInformation("Successfully imported {Count} dishes from {FilePath}", parsed.Count, filePath);
            
            return true;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to import menu from file for date {Date}", date);
            return false;
        }
    }
}
