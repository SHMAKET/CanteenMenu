namespace Data.Models;

public class Order : BaseModel
{
    private int _id;
    public int Id
    {
        get => _id; 
        set => SetProperty(ref _id, value);
    }

    private int _employeeId;
    public int EmployeeId
    {
        get => _employeeId; 
        set => SetProperty(ref _employeeId, value);
    }
    private Employee _employee = null!;
    public Employee Employee
    {
        get => _employee; 
        set => SetProperty(ref _employee, value);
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
        set => SetProperty(ref _menu, value);
    }

    private DateTime _orderTime;
    public DateTime OrderTime
    {
        get => _orderTime; 
        set =>  SetProperty(ref _orderTime, value);
    }

    private decimal? _priceFixed;
    public decimal? PriceFixed
    {
        get => _priceFixed; 
        set => SetProperty(ref _priceFixed, value);
    }

    private List<OrderDish> _orderDishes = [];
    public List<OrderDish> OrderDishes
    {
        get => _orderDishes; 
        set => SetProperty(ref _orderDishes, value);
    }
}