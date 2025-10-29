using Cake.Order.Ports;

namespace Cake.Order.Repositories;

public class OrderProjection : IOrderProjection
{
    private readonly Dictionary<string, List<OrderListItem>> _userOrders = new();
    private readonly List<AdminOrderListItem> _adminOrders = [];

    public Task<IEnumerable<OrderListItem>> GetUserOrdersAsync(string userId)
    {
        if (_userOrders.TryGetValue(userId, out var orders))
        {
            return Task.FromResult<IEnumerable<OrderListItem>>(orders);
        }
        return Task.FromResult<IEnumerable<OrderListItem>>([]);
    }

    public Task<IEnumerable<AdminOrderListItem>> GetAllOrdersAsync()
    {
        return Task.FromResult<IEnumerable<AdminOrderListItem>>(_adminOrders.ToList());
    }

    public void AddUserOrder(string userId, OrderListItem order)
    {
        if (!_userOrders.ContainsKey(userId))
        {
            _userOrders[userId] = [];
        }
        _userOrders[userId].Add(order);
    }

    public void AddAdminOrder(AdminOrderListItem order)
    {
        _adminOrders.Add(order);
    }
}

