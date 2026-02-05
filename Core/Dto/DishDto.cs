namespace Core.Dto;

public class DishDto
{
    public int? Id { get; set; } = null;
    public string Name { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public DateOnly MenuDate { get; init; }
}