namespace Data.Models;

public class Menu : BaseModel
{
    private int _id;
    public int Id
    {
        get => _id; 
        set => SetProperty(ref _id, value);
    }

    private DateOnly _menuDate;
    public DateOnly MenuDate
    {
        get => _menuDate; 
        set =>  SetProperty(ref _menuDate, value);
    }

    private List<Dish> _dishes = [];
    public List<Dish> Dishes
    {
        get => _dishes; 
        set => SetProperty(ref _dishes, value);
    }

    private List<Order> _orders = [];
    public List<Order> Orders
    {
        get => _orders; 
        set => SetProperty(ref _orders, value);
    }
}