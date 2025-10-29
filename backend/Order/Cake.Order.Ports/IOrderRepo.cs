namespace Cake.Order.Ports;

public interface IOrderRepo
{
    Task<IEnumerable<OrderEntity>> GetOrdersByUserIdAsync(string userId);
    Task<IEnumerable<OrderEntity>> GetAllOrdersAsync();
    Task SaveOrderAsync(OrderEntity order);
}

public class OrderEntity
{
    public string Id { get; set; } = string.Empty;
    public string OrderNumber { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public decimal TotalAmount { get; set; }
}

