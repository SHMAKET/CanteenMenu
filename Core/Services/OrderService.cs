using Core.Dto;
using Core.Interfaces;
using Data;
using Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace Core.Services;

public class OrderService(IMemoryCache cache, DatabaseContext db) : IOrderService
{
    public async Task CreateOrderAsync(OrderDto orderDto)
    {
        var employee = await db.Employees.FirstOrDefaultAsync(e => e.PersonnelNumber == orderDto.PersonnelNumber);

        if (employee == null)
        {
            employee = new Employee
            {
                FullName = orderDto.FullName,
                PersonnelNumber = orderDto.PersonnelNumber
            };
            db.Employees.Add(employee);
        }

        var dishesInOrder = new Dictionary<Dish, uint>();
        decimal orderSum = 0;
        foreach (var item in orderDto.Items)
        {
            var dish = db.Dishes.Include(d => d.Menu).FirstOrDefault(d => d.Id == item.Dish.Id);
            
            if (dish == null) 
                throw new InvalidDataException("Dish not found");
            dishesInOrder.Add(dish,  item.Quantity);
            
            orderSum +=  dish.Price * item.Quantity;
        }
        
        var menuDate = dishesInOrder.Keys.First().Menu.MenuDate;
        if (dishesInOrder.Keys.Any(d => d.Menu.MenuDate != menuDate))
            throw new InvalidOperationException("The dishes belong to different menu dates.");

        var menu = db.Menus.FirstOrDefault(m => m.MenuDate == menuDate);
        if (menu == null) 
            throw new InvalidDataException("Menu not found");
        
        var order = new Order
        {
            Employee = employee,
            Menu = menu,
            OrderTime = DateTime.Now,
            PriceFixed = orderSum
        };
        db.Orders.Add(order);
        
        db.OrderDishes.AddRange(dishesInOrder.Select( 
            dish => new OrderDish 
            {
                Dish = dish.Key, 
                Quantity = dish.Value, 
                Order = order 
            }));
        
        
        await db.SaveChangesAsync();
    }

    public IReadOnlyList<OrderDto> GetOrders(DateOnly date)
    {
        var key = $"menu_{date}";
        
        if (cache.TryGetValue<IReadOnlyList<OrderDto>>(key, out var cached))
            if (cached != null) return cached;

        var result = db.Orders
            .AsNoTracking()
            .Where(o => o.Menu.MenuDate == date)
            .Select(o => new OrderDto
            {
                FullName = o.Employee.FullName,
                PersonnelNumber = o.Employee.PersonnelNumber,
                Items = o.OrderDishes.Select(od => new OrderItemDto
                {
                    Quantity = od.Quantity,
                    Dish = new DishDto
                    {
                        Id =  od.Dish.Id,
                        Name = od.Dish.Name,
                        Price = od.Dish.Price,
                        MenuDate = od.Dish.Menu.MenuDate
                    }
                }).ToList()
            })
            .ToList();

        if (result.Count > 0)
        {
            cache.Set( key, result,
                TimeSpan.FromSeconds(30) );
        }

        return result;
    }
}