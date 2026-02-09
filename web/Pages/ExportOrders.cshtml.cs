using Core.Dto;
using Core.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.IdentityModel.Tokens;

namespace web.Pages;

public class ExportOrdersModel(
    ILogger<ExportOrdersModel> logger, 
    IOrderService orderService) : PageModel
{
    
    public IReadOnlyList<OrderDto>? OrderDtos { get; set; }
    public DateOnly? SelectDate { get; set; }
    
    public IActionResult OnGetOrders()
    {
        string? requestDate = Request.Query["date"];
        if (requestDate == null || requestDate.IsNullOrEmpty()) return Page();

        var selectDate = DateOnly.Parse(requestDate);
        OrderDtos = orderService.GetOrders(selectDate);
        selectDate = selectDate;
        
        return Page();
    }
}