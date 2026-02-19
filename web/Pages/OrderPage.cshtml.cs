using Core.Dto;
using Core.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;

namespace web.Pages;

public class OrderPageModel(
    ILogger<OrderPageModel> logger, 
    IDishesService dishesService, 
    IOrderService orderService,
    IMenuImportService menuImportService,
    IOptions<Core.AppOptions> options,
    IOrderExcelExportService orderExcelExportService) : PageModel
{
    private readonly DateOnly _todayDate = DateOnly.FromDateTime(DateTime.Now);
    
    /// <summary>
    /// GET handler: returns list of available dishes for today
    /// </summary>
    public async Task<IActionResult> OnGetMealsAsync()
    {
        try
        {
            var meals = await dishesService.GetListMenuAsync(_todayDate);

            if (meals.Count != 0) return new JsonResult(meals);
            var imported = await menuImportService.TryImportFromFileAsync(_todayDate);
            if (imported)
                meals = await dishesService.GetListMenuAsync(_todayDate);

            return new JsonResult(meals);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to load meals");
            return new JsonResult(new { error = "Failed to load meals" })
            {
                StatusCode = 500
            };
        }
    }

    /// <summary>
    /// POST handler: creates new order
    /// Accepts JSON body with order data
    /// </summary>
    public async Task<IActionResult> OnPostCreateOrderAsync([FromBody] CreateOrderRequest? request)
    {
        // Validation
        if (request == null)
        {
            return new JsonResult(new { success = false, error = "Invalid request" })
            {
                StatusCode = 400
            };
        }

        if (string.IsNullOrWhiteSpace(request.PersonnelNumber))
        {
            return new JsonResult(new { success = false, error = "Personnel number is required" })
            {
                StatusCode = 400
            };
        }

        if (string.IsNullOrWhiteSpace(request.FullName))
        {
            return new JsonResult(new { success = false, error = "Full name is required" })
            {
                StatusCode = 400
            };
        }

        if (request.Items.Count == 0)
        {
            return new JsonResult(new { success = false, error = "Order must contain at least one item" })
            {
                StatusCode = 400
            };
        }

        // Validate each item
        foreach (var item in request.Items)
        {
            if (item.DishId <= 0)
            {
                return new JsonResult(new { success = false, error = "Invalid dish ID" })
                {
                    StatusCode = 400
                };
            }

            if (item.Quantity <= 0)
            {
                return new JsonResult(new { success = false, error = "Quantity must be greater than zero" })
                {
                    StatusCode = 400
                };
            }
        }

        // Map to domain DTOs
        var orderItems = request.Items.Select(item => new OrderItemDto
        {
            Dish = new DishDto { Id = item.DishId },
            Quantity = Convert.ToUInt32(item.Quantity)
        }).ToList();

        try
        {
            var newOrder = new OrderDto
            {
                FullName = request.FullName,
                PersonnelNumber = request.PersonnelNumber,
                Items = orderItems
            };

            await orderService.CreateOrderAsync(newOrder);

            var orderPath = Core.FileFinder.FindFile(
                $@"^(?!~\$)Заявка\s*на\s*0?{_todayDate.Day}[.,\-_]0?{_todayDate.Month}[.,\-_]{_todayDate.Year}\.xlsx?$", 
                options.Value.OrderDirPath);
            
            if (orderPath is null || !await orderExcelExportService.InsertToExcel(newOrder, orderPath))
                return new JsonResult(new { success = false, error = "Не удалось заполнить excel файл" });

            logger.LogInformation(
                "Order created successfully for {PersonnelNumber} ({FullName}), {ItemCount} items",
                request.PersonnelNumber,
                request.FullName,
                request.Items.Count
            );

            return new JsonResult(new { success = true });
        }
        catch (Microsoft.EntityFrameworkCore.DbUpdateException ex)
        {
            logger.LogError(ex, "Failed to create order {mess}", ex.InnerException?.Message);
            
            return new JsonResult(new { success = false, error = $"{ex.InnerException?.Message}" })
            {
                StatusCode = 500
            };
        }
        catch (Exception ex)
        {
            logger.LogError(
                ex,
                "Failed to create order for {PersonnelNumber}",
                request.PersonnelNumber
            );

            return new JsonResult(new { success = false, error = $"{ex.Message}" })
            {
                StatusCode = 500
            };
        }
    }
    
    /// <summary>
    /// Request model for creating an order
    /// </summary>
    public record CreateOrderRequest
    {
        public string PersonnelNumber { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public IReadOnlyList<OrderItemRequest> Items { get; set; } = [];
    }

    /// <summary>
    /// Single item in the order
    /// </summary>
    public record OrderItemRequest
    {
        public int DishId { get; set; }
        public int Quantity { get; set; }
    }
}