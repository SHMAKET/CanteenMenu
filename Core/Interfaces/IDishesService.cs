using Core.Dto;

namespace Core.Interfaces;

public interface IDishesService
{
    Task<IReadOnlyList<DishDto>> GetListMenuAsync(DateOnly date);
    Task<IReadOnlyList<DishDto>> GetDishesByIdsAsync(IEnumerable<int> ids);
    public DishDto? GetDishById(int id);
}