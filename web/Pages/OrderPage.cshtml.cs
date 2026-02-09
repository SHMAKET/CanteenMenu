using Core.Dto;
using Core.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace web.Pages;

public class OrderPageModel(
    ILogger<OrderPageModel> logger, 
    IDishesService dishesService, 
    IOrderService orderService) : PageModel
{
    private readonly ILogger<OrderPageModel> _logger = logger;
    private readonly DateOnly _todayDate = DateOnly.FromDateTime(DateTime.Now);
    
    public async Task<IActionResult> OnGetMealsAsync() => 
        new JsonResult(await dishesService.GetListMenuAsync(_todayDate));

    public async Task OnGetOrderAsync()
    {
        //var menu = await dishesService.GetListMenuAsync(_todayDate);
        var personnelNumber = Request.Query["personnelNumber"].ToString();
        var fio = Request.Query["FIO"].ToString();
        var orderItems = new List<OrderItemDto>();
        
        int index = 0;
        while (Request.Query.ContainsKey($"meals[{index}].Id"))
        {
            var Id = int.Parse(Request.Query[$"meals[{index}].Id"]);
            var Qty = uint.Parse(Request.Query[$"meals[{index}].Qty"]);

            orderItems.Add(new OrderItemDto {  Dish = new DishDto {Id = Id}, Quantity = Qty });

            index++;
        }

        try
        {
            await orderService.CreateOrderAsync(new OrderDto
            {
                FullName = fio,
                PersonnelNumber = personnelNumber,
                Items = orderItems
            });
        }
        catch (Exception e)
        {
            //Console.WriteLine($"{e.GetType().FullName} - {e.Message}");
            throw e;
        }
    }
}