namespace Core.Dto;

public class OrderItemDto
{
    public uint Quantity { get; init; }
    public required DishDto Dish { get; init; }
}