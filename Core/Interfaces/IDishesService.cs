using Core.Dto;

namespace Core.Interfaces;

public interface IDishesService
{
    Task<IReadOnlyList<DishDto>> GetMenuAsync(DateOnly date);
}