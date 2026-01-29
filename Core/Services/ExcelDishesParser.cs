using Data.Models;
using ExcelDataReader;

namespace Core.Services;

public class ExcelDishesParser : IExcelDishesParser
{
    public IReadOnlyList<Dish> Parse(Stream excelStream)
    {
        System.Text.Encoding.RegisterProvider(
            System.Text.CodePagesEncodingProvider.Instance);

        using var reader = ExcelReaderFactory.CreateReader(excelStream);
        var dataSet = reader.AsDataSet();
        var table = dataSet.Tables[0];

        var result = new List<Dish>();
        
        for (var i = 4; i < table.Rows.Count; i++)
        {
            var row = table.Rows[i];
            
            var name = row[1];

            if (name == DBNull.Value)
                continue;

            if (!decimal.TryParse(row[3].ToString(), out var price))
                continue;
            
            result.Add(new Dish {  Name = name.ToString()!, Price = price });
        }

        return result;
    }
}