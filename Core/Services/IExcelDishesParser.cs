namespace Core.Services;

using Data.Models;

public interface IExcelDishesParser
{
    IReadOnlyList<Dish> Parse(Stream excelStream);
}