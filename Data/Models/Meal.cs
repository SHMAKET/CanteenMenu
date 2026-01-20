namespace Data.Models;

public class Meal(string name, double price)
{
    public string Name { get; set; } = name;
    public double Price { get; set; } = price;
}