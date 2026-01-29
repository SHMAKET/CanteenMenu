namespace Data.Models;

public class Dish : BaseModel
{
    private int _id;
    public int Id
    {
        get => _id;
        set => SetProperty(ref _id, value);
    }

    private int _menuId;
    public int MenuId
    {
        get => _menuId; 
        set => SetProperty(ref _menuId, value);
    }
    private Menu _menu = null!;
    public Menu Menu
    {
        get => _menu; 
        set =>  SetProperty(ref _menu, value);
    }

    private string _name = string.Empty;
    public string Name
    {
        get => _name; 
        set => SetProperty(ref _name, value);
    }

    private decimal _price;
    public decimal Price
    {
        get => _price; 
        set => SetProperty(ref _price, value);
    }

    private List<OrderDish> _orderDishes = [];
    public List<OrderDish> OrderDishes
    {
        get => _orderDishes; 
        set => SetProperty(ref _orderDishes, value);
    }
}