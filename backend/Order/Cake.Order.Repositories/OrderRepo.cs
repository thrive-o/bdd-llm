using Cake.Order.Ports;

namespace Cake.Order.Repositories;

public class OrderRepo : IOrderRepo
{
    private readonly List<OrderEntity> _orders = [];

    public Task<IEnumerable<OrderEntity>> GetOrdersByUserIdAsync(string userId)
    {
        var orders = _orders.Where(o => o.UserId == userId).ToList();
        return Task.FromResult<IEnumerable<OrderEntity>>(orders);
    }

    public Task<IEnumerable<OrderEntity>> GetAllOrdersAsync()
    {
        return Task.FromResult<IEnumerable<OrderEntity>>(_orders.ToList());
    }

    public Task SaveOrderAsync(OrderEntity order)
    {
        _orders.Add(order);
        return Task.CompletedTask;
    }
}

