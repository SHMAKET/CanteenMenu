using Data.Models;
using ExcelDataReader;

namespace Core.Services;

public class ExcelMealParser : IExcelMealParser
{
    public IReadOnlyList<Meal> Parse(Stream excelStream)
    {
        System.Text.Encoding.RegisterProvider(
            System.Text.CodePagesEncodingProvider.Instance);

        using var reader = ExcelReaderFactory.CreateReader(excelStream);
        var dataSet = reader.AsDataSet();
        var table = dataSet.Tables[0];

        var result = new List<Meal>();
        
        for (var i = 4; i < table.Rows.Count; i++)
        {
            var row = table.Rows[i];
            
            var name = row[1];

            if (name == DBNull.Value)
                continue;

            if (!double.TryParse(row[3].ToString(), out var price))
                continue;

            result.Add(new Meal(name.ToString()!, price));
        }

        return result;
    }
}