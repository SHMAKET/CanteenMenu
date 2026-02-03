using Core.Dto;
using Core.Interfaces;
using ExcelDataReader;

namespace Core.Services;

public class ExcelDishesParser : IExcelDishesParser
{
    public IReadOnlyList<DishDto> Parse(Stream excelStream)
    {
        System.Text.Encoding.RegisterProvider(
            System.Text.CodePagesEncodingProvider.Instance);

        using var reader = ExcelReaderFactory.CreateReader(excelStream);
        var dataSet = reader.AsDataSet();
        var table = dataSet.Tables[0];

        var date = ParseMenuDate(table.Rows[2][1].ToString());
        if (date == null)
            throw new Exception( "Не удалось загрузить файл, ошибка даты" );
        
        var result = new List<DishDto>();
        
        for (var i = 4; i < table.Rows.Count; i++)
        {
            var row = table.Rows[i];
            var name = row[1];

            if (name == DBNull.Value)
                continue;

            if (!decimal.TryParse(row[3].ToString(), out var price))
                continue;
            
            result.Add(new DishDto {  
                Name = name.ToString()!, 
                Price = price, 
                MenuDate =  new DateOnly( 
                    date.Value.Year, 
                    date.Value.Month, 
                    date.Value.Day) 
            });
        }

        return result;
    }

    private static readonly Dictionary<string, int> Months = new()
    {
        { "январ",   1 }, { "феврал", 2 }, { "март",    3 },
        { "апрел",   4 }, { "ма",     5 }, { "июн",     6 },
        { "июл",     7 }, { "август", 8 }, { "сентябр", 9 },
        { "октябр", 10 }, { "ноябр", 11 }, { "декабр", 12 }
    };
    
    private static string Normalize(string input)
    {
        return input
            .ToLower()
            .Replace("ё", "е")
            .Replace(".", "")
            .Replace(",", "")
            .Replace("г", "")
            .Trim();
    }
    
    private static DateOnly? ParseMenuDate(string? input)
    {
        if (string.IsNullOrEmpty(input)) return null;
        input = Normalize(input);

        var parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        int? day = null;
        int? month = null;
        int? year = null;

        foreach (var p in parts)
        {
            if (day == null && int.TryParse(p, out var d) && d is > 0 and <= 31)
            {
                day = d;
                continue;
            }

            if (year == null && int.TryParse(p, out var y) && y > 1900)
            {
                year = y;
                continue;
            }

            if (month == null)
            {
                foreach (var m in Months)
                {
                    if (p.StartsWith(m.Key))
                    {
                        month = m.Value;
                        break;
                    }
                }
            }
        }

        if (day == null || month == null || year == null)
            return null;

        return new DateOnly(year.Value, month.Value, day.Value);
    }
}
