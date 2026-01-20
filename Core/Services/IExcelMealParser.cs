namespace Core.Services;

using Data.Models;

public interface IExcelMealParser
{
    IReadOnlyList<Meal> Parse(Stream excelStream);
}