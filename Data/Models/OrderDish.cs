namespace Data.Models;

public class OrderDish : BaseModel
{
    private int _orderId;
    public int OrderId
    {
        get => _orderId; 
        set => SetProperty(ref _orderId, value);
    }
    private Order _order = null!;
    public Order Order
    {
        get => _order; 
        set => SetProperty(ref _order, value);
    }

    private int _dishId;
    public int DishId
    {
        get => _dishId; 
        set => SetProperty(ref _dishId, value);
    }
    private Dish _dish = null!;
    public Dish Dish
    {
        get => _dish; 
        set =>  SetProperty(ref _dish, value);
    }

    private uint _quantity;
    public uint Quantity
    {
        get => _quantity; 
        set => SetProperty(ref _quantity, value);
    }
}