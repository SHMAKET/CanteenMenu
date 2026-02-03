using Core.Interfaces;
using Core.Dto;
using Data;
using Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Core.Services;

public class MenuImportService(DatabaseContext db) : IMenuImportService
{
    private readonly DatabaseContext _db = db;
    public async Task ImportAsync(IEnumerable<DishDto> dishes)
    {
        IEnumerable<DishDto> dishDtos = dishes.ToList();
        if (!dishDtos.Any())
            throw new InvalidOperationException("Dishes are empty");

        var menuDate = dishDtos.First().MenuDate;

        var menu = await _db.Menus
            .Include(m => m.Dishes)
            .FirstOrDefaultAsync(m => m.MenuDate == menuDate);

        if (menu == null)
        {
            menu = new Menu
            {
                MenuDate = menuDate,
                Dishes = []
            };

            _db.Menus.Add(menu);
        }
        else
        {
            _db.Dishes.RemoveRange(menu.Dishes);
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

        await _db.SaveChangesAsync();
    }
}
