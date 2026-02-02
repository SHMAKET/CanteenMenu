using Core.Dto;

namespace Core.Services;

using Data.Models;

public interface IExcelDishesParser
{
    IReadOnlyList<DishDto> Parse(Stream excelStream);
}