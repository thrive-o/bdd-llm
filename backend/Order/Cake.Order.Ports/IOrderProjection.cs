namespace Cake.Order.Ports;

public interface IOrderProjection
{
    Task<IEnumerable<OrderListItem>> GetUserOrdersAsync(string userId);
    Task<IEnumerable<AdminOrderListItem>> GetAllOrdersAsync();
}

public record OrderListItem(string OrderNumber, DateTime Date, decimal TotalAmount);

public record AdminOrderListItem(string OrderNumber, string UserId, DateTime Date, decimal TotalAmount);
