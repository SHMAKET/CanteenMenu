using Core.Dto;

namespace Core.Interfaces;

using Data.Models;

public interface IExcelDishesParser
{
    IReadOnlyList<DishDto> Parse(Stream excelStream);
}