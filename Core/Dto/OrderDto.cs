namespace Core.Dto;

public class OrderDto
{
    public string FullName { get; init; } = string.Empty;
    public string PersonnelNumber { get; init; } = string.Empty;
    public List<OrderItemDto> Items { get; init; } = [];
    public decimal TotalSum => Items.Sum(i => i.Dish.Price * i.Quantity);
}