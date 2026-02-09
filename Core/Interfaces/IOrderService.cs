using Core.Dto;

namespace Core.Interfaces;

public interface IOrderService
{
    Task CreateOrderAsync(OrderDto orderDto);
    IReadOnlyList<OrderDto> GetOrders(DateOnly date);
}