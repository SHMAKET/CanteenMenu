using Core.Dto;
using Core.Interfaces;
using Data;
using Microsoft.EntityFrameworkCore;

namespace Core.Services;

public class DishesService(DatabaseContext db) : IDishesService
{
    public async Task<IReadOnlyList<DishDto>> GetMenuAsync(DateOnly date)
    {
        var a = await db.Dishes
            .AsNoTracking()
            .Where(d => d.Menu.MenuDate == date)
            .Select(d => new DishDto()
            {
                Id = d.Id,
                Name = d.Name,
                Price = d.Price,
                MenuDate =  d.Menu.MenuDate
            })
            .ToListAsync();
        return a;
    }
}