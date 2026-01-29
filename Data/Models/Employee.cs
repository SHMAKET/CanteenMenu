namespace Data.Models;

public class Employee : BaseModel
{
    private int _id;
    public int Id
    {
        get => _id;
        set => SetProperty(ref _id, value);
    }

    private string _personnelNumber = string.Empty;
    public string PersonnelNumber
    {
        get => _personnelNumber; 
        set => SetProperty(ref _personnelNumber, value);
    }

    private string _fullName = string.Empty;
    public string FullName
    {
        get => _fullName; 
        set => SetProperty(ref _fullName, value);
    }

    private List<Order> _orders = [];
    public List<Order> Orders
    {
        get => _orders; 
        set => SetProperty(ref _orders, value);
    }
}