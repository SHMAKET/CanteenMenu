using ClosedXML.Excel;
using Core.Dto;
using Core.Interfaces;
using Microsoft.Extensions.Logging;

namespace Core.Services;

public class OrderExcelExportService(
    IDishesService dishesService,
    ILogger<IOrderExcelExportService> logger
    ): IOrderExcelExportService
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
            
            row.Height = (text.Count(c => c == '\n') + 1) * 60;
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
    
    
    public async Task<bool> InsertToExcel(OrderDto order, string path)
    {
        return await Task.Run(async () =>
        {
            const int retryCount = 90;
            const int delayMinutes = 1;

            for (var i = 0; i < retryCount; i++)
            {
                if (IsFileOpenedByAnotherProcess(path))
                {
                    if (i == retryCount - 1)
                        break;
                
                    await Task.Delay(TimeSpan.FromMinutes(delayMinutes));
                    continue;
                }
                
                var tempPath = Path.GetTempFileName();
                var backupPath = path + ".bak";
                FileStream? lockStream = null;
                File.Copy(path, backupPath, overwrite: true);

                try
                {
                    lockStream = new FileStream(
                        path,
                        FileMode.Open,
                        FileAccess.ReadWrite,
                        FileShare.None
                    );
                    CreateLockFile(path);
                    logger.LogInformation("file {path} locked", path);

                    using var workbook = new XLWorkbook(lockStream);
                    var worksheet = workbook.Worksheet(1);

                    var sumRow = FindSumRow(worksheet);
                    if (sumRow == 0)
                    {
                        logger.LogError("file {path} processing error", path);
                        return false;
                    }

                    var insertRow = FindFirstEmptyRow(worksheet, sumRow);
                    var dishes = await dishesService.GetDishesByIdsAsync(
                        order.Items.Select(o => o.Dish.Id).ToList());
                    var dishDict = dishes.ToDictionary(d => d.Id);
                    var formatItems = FormatItems(order.Items, dishDict);

                    worksheet.Cell(insertRow, 1).Value = order.PersonnelNumber;
                    worksheet.Cell(insertRow, 2).Value = order.FullName;
                    worksheet.Cell(insertRow, 5).Value = formatItems;

                    worksheet.Row(insertRow).Height = (formatItems.Count(c => c == '\n') + 1) * 45;
                    worksheet.Row(insertRow).Unhide();
                    worksheet.Row(insertRow).Style.Font.Bold = false;

                    if (insertRow == sumRow)
                    {
                        worksheet.Row(sumRow).InsertRowsBelow(1);
                        var newSumRow = sumRow + 1;
                        var formula = worksheet.Cell(sumRow, 3).FormulaA1;
                        worksheet.Cell(newSumRow, 3).FormulaA1 = UpdateSumFormula(formula, insertRow);
                        worksheet.Cell(sumRow, 3).Clear();
                    }

                    workbook.SaveAs(tempPath);
                    logger.LogInformation("save as {tempPath}", tempPath);
                    return true;
                }
                catch (IOException ex)
                {
                    if (i == retryCount - 1)
                        break;

                    logger.LogError("IOException: {ex}", ex.Message);
                    await Task.Delay(TimeSpan.FromMinutes(delayMinutes));
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "An error occured while inserting order\n{ex}", ex.Message);
                    await Task.Delay(TimeSpan.FromMinutes(delayMinutes));
                }
                finally
                {
                    lockStream?.DisposeAsync();
                    DeleteLockFile(path);
                    if (File.Exists(tempPath))
                    {
                        File.Copy(tempPath, path, true);
                        File.Delete(tempPath);
                    }
                    logger.LogInformation("file {path} unlock", path);
                }
            }

            logger.LogWarning("the number of attempts has been exhausted");
            return false;
        });
    }
    
    private static int FindSumRow(IXLWorksheet worksheet)
    {
        var lastRow = worksheet.LastRowUsed()?.RowNumber() ?? 0;
        
        for (var row = 4; row <= lastRow; row++)
        {
            var cell = worksheet.Cell(row, 3);
            if (cell.HasFormula && cell.FormulaA1.StartsWith("SUM", StringComparison.OrdinalIgnoreCase))
                return row;
        }

        return 0;
    }
    
    private static int FindFirstEmptyRow(IXLWorksheet worksheet, int sumRow)
    {
        for (var row = 4; row < sumRow; row++)
        {
            if (worksheet.Cell(row, 5).IsEmpty())
                return row;
        }

        return sumRow;
    }
    
    private static string FormatItems(List<OrderItemDto> items, Dictionary<int, DishDto> dishDict)
    {
        return string.Join(";\n", items.Select(i => 
            $"{dishDict[i.Dish.Id].Name}" + 
            (i.Quantity > 1 ? $" - {i.Quantity}шт." : string.Empty)));
    }
    
    private static string UpdateSumFormula(string formula, int newRow)
    {
        var match = System.Text.RegularExpressions.Regex.Match(formula, @"SUM\(C(\d+):C(\d+)\)", 
            System.Text.RegularExpressions.RegexOptions.IgnoreCase);

        if (!match.Success) return formula;
        var startRow = match.Groups[1].Value;
        var endRow = int.Parse(match.Groups[2].Value) + 1;
        return $"SUM(C{startRow}:C{endRow})";
    }
    
    private static string GetLockFilePath(string path)
    {
        var directory = Path.GetDirectoryName(path)!;
        var fileName = Path.GetFileName(path);
        return Path.Combine(directory, $"~${fileName}");
    }

    private static bool IsFileOpenedByAnotherProcess(string path)
    {
        return File.Exists(GetLockFilePath(path));
    }

    private static void CreateLockFile(string path)
    {
        var lockPath = GetLockFilePath(path);
        using var fs = File.Create(lockPath);
    }

    private static void DeleteLockFile(string path)
    {
        var lockPath = GetLockFilePath(path);
        if (File.Exists(lockPath))
            File.Delete(lockPath);
    }
}