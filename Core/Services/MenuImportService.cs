using System.Text.RegularExpressions;
using Core.Interfaces;
using Core.Dto;
using Data;
using Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Core.Services;

public class MenuImportService(
    DatabaseContext db, 
    ILogger<MenuImportService> logger,
    IExcelDishesParser parser) : IMenuImportService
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
            var filePath = FindMenuFile(date);
            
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
    private string? FindMenuFile(DateOnly date)
    {
        try
        {
#if DEBUG
            const string networkPath = @"/mnt/deploySite/Меню столовой/";
#endif
#if RELEASE
            const string networkPath = @"\\93.100.103.7\sharing\Меню столовой";
#endif
            
            if (!Directory.Exists(networkPath))
            {
                logger.LogWarning("Network share {Path} is not accessible", networkPath);
                return null;
            }

            var pattern = $@"Меню\s*0?{date.Day}[.,\-_]0?{date.Month}[.,\-_]{date.Year}\.xls$";
            var regex = new Regex(pattern, RegexOptions.IgnoreCase);

            logger.LogInformation("Searching for menu file matching pattern: {Pattern} in {Path}", pattern, networkPath);

            return Directory
                .EnumerateFiles(networkPath, "*.xls", SearchOption.AllDirectories)
                .FirstOrDefault(f => regex.IsMatch(Path.GetFileName(f)));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to search for menu file for date {Date}", date);
            return null;
        }
    }
}
