namespace Cake.Order.Domain.Events;

public record OrdersRetrievedEvent(string UserId, IEnumerable<OrderDto> Orders);

public record OrderDto(string OrderNumber, DateTime Date, decimal TotalAmount);
