using ClosedXML.Excel;
using Core.Dto;
using Core.Interfaces;

namespace Core.Services;

public class OrderExcelExportService: IOrderExcelExportService
{
    public byte[] ExportOrders(
        DateOnly date,
        IReadOnlyCollection<OrderDto> orders,
        string templatePath)
    {
        using var workbook = new XLWorkbook(templatePath);
        var ws = workbook.Worksheet(1);

        ReplaceMarker(ws, "<DATE>", date.ToString("dd.MM.yyyy г."));
        
        var templateRow = FindTemplateRow(ws);
        var templateRowNumber = templateRow.RowNumber();
        var count = orders.Count;
        
        if (count > 1)
            ws.Row(templateRowNumber)
                .InsertRowsBelow(count - 1);

        for (var i = 1; i < count; i++)
            ws.Row(templateRowNumber)
                .CopyTo(ws.Row(templateRowNumber + i));
        
        var currentRow = templateRowNumber;
        foreach (var order in orders)
        {
            FillRow(ws.Row(currentRow), order);
            currentRow++;
        }

        RebuildTotalFormula(ws, templateRowNumber, currentRow - 1);

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }
    
    // ---------- helpers ----------
    private static void ReplaceMarker(IXLWorksheet ws, string marker, string value)
    {
        foreach (var cell in ws.CellsUsed())
        {
            var text = cell.GetString();
            if (!text.Contains(marker)) continue;
            cell.Value = text.Replace(marker, value);
            return;
        }
    }
    
    private static IXLRow FindTemplateRow(IXLWorksheet ws)
    {
        return ws.RowsUsed().First(r =>
            r.CellsUsed().Any(c =>
                c.GetString().Contains("<PN>") ||
                c.GetString().Contains("<FullName>") ||
                c.GetString().Contains("<Sum>") ||
                c.GetString().Contains("<Order>")
            ));
    }
    
    private static void FillRow(IXLRow row, OrderDto order)
    {
        foreach (var cell in row.CellsUsed())
        {
            var text = cell.GetString();
            if (string.IsNullOrEmpty(text))
                continue;

            var raw = cell.GetString().Trim();
            
            if (raw == "<Sum>")
            {
                cell.Value = order.TotalSum;
                cell.Style.NumberFormat.Format = "#,##0.00";
                continue;
            }

            text = text.Replace("<PN>", order.PersonnelNumber);
            text = text.Replace("<FullName>", order.FullName);
            text = text.Replace("<Sum>", order.TotalSum.ToString("F2"));
            text = text.Replace(
                "<Order>",
                string.Join("\n", order.Items.Select(i =>
                    $"{i.Quantity} шт - {i.Dish.Name}"
                ))
            );

            cell.Value = text;

            if (text.Contains('\n'))
                cell.Style.Alignment.WrapText = true;
            
            row.Height = Math.Max(row.Height, (text.Count(c => c == '\n') + 1) * 60);
        }
    }
    
    private static void RebuildTotalFormula(
        IXLWorksheet ws,
        int dataStartRow,
        int dataEndRow)
    {
        var totalCell = ws.CellsUsed()
            .FirstOrDefault(c => c.GetString().Contains("<TOTAL>"));

        if (totalCell == null)
            return;

        var col = totalCell.Address.ColumnLetter;

        totalCell.FormulaA1 =
            $"SUM({col}{dataStartRow}:{col}{dataEndRow})";
    }
}