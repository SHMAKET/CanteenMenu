using Core.Dto;

namespace Core.Interfaces;

public interface IMenuImportService
{
    Task ImportAsync(IEnumerable<DishDto> dishes);
    Task<bool> TryImportFromFileAsync(DateOnly date);
}