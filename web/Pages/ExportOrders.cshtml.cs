using System.Text.Json;
using Core.Dto;
using Core.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.IdentityModel.Tokens;

namespace web.Pages;

public class ExportOrdersModel(
    ILogger<ExportOrdersModel> logger, 
    IOrderService orderService,
    IOrderExcelExportService orderExcelExportService) : PageModel
{
    private const string TempKey = "PreviewExportOrders";
    
    public IReadOnlyList<OrderDto>? OrderDtos { get; set; }
    
    public IActionResult OnGetOrders()
    {
        string? requestDate = Request.Query["date"];
        if (requestDate == null || requestDate.IsNullOrEmpty()) return Page();

        var selectDate = DateOnly.Parse(requestDate);
        OrderDtos = orderService.GetOrders(selectDate);
        TempData[TempKey] = JsonSerializer.Serialize(OrderDtos);
        selectDate = selectDate;
        
        return Page();
    }

    public IActionResult OnGetExcel()
    {
        if (!TempData.TryGetValue(TempKey, out var json))
        {
            throw new Exception("Нет данных для подтверждения");
        }
        OrderDtos = JsonSerializer.Deserialize<List<OrderDto>>(json!.ToString()!);
        if (OrderDtos == null || !OrderDtos.Any())
        {
            throw new Exception("Список заков пуст");
        }

        var path = "wwwroot/OrderTemplate.xlsx";
        var date = OrderDtos![0].Items[0].Dish.MenuDate;

        var fileBytes = orderExcelExportService
            .ExportOrders(date, OrderDtos!, path);

        return File(
            fileBytes,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"Orders_{date:yyyyMMdd}-{DateTime.Now:HHmmss}.xlsx");
    }
}