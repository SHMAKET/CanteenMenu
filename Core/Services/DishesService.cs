using Core.Dto;
using Core.Interfaces;
using Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace Core.Services;

public class DishesService(IMemoryCache cache, DatabaseContext db) : IDishesService
{
    public async Task<IReadOnlyList<DishDto>> GetListMenuAsync(DateOnly date)
    {
        var key = $"menu_{date}";

        if (cache.TryGetValue<IReadOnlyList<DishDto>>(key, out var cached))
            if (cached != null) return cached;

        var result = await db.Dishes
            .AsNoTracking()
            .Where(d => d.Menu.MenuDate == date)
            .Select(d => new DishDto
            {
                Id = d.Id,
                Name = d.Name,
                Price = d.Price,
                MenuDate = d.Menu.MenuDate
            })
            .ToListAsync();

        if (result.Count > 0)
        {
            cache.Set(
                key,
                result,
                TimeSpan.FromHours(3)
            );
        }

        return result;
    }

    public async Task<IReadOnlyList<DishDto>> GetDishesByIdsAsync(IEnumerable<int> ids)
    {
        var idList = ids.ToList();
    
        var dishes = await db.Dishes
            .AsNoTracking()
            .Include(dish => dish.Menu)
            .Where(d => idList.Contains(d.Id))
            .ToListAsync();
    
        return dishes.Select(dish => new DishDto
        {
            Id = dish.Id,
            Name = dish.Name,
            MenuDate = dish.Menu.MenuDate,
            Price = dish.Price,
        }).ToList();
    }


    public DishDto? GetDishById(int id)
    {
        var dish = db.Dishes
            .AsNoTracking()
            .Include(dish => dish.Menu)
            .FirstOrDefault(d => d.Id == id);
        
        if (dish is null) return null;
        
        return new DishDto
        {
            Id = dish.Id,
            Name = dish.Name,
            MenuDate = dish.Menu.MenuDate,
            Price = dish.Price,
        };
    }
}