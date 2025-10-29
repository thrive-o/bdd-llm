namespace Cake.Order.Domain.Events;

public record AllOrdersRetrievedEvent(string AdminUserId, IEnumerable<AdminOrderDto> Orders);

public record AdminOrderDto(string OrderNumber, string UserId, DateTime Date, decimal TotalAmount);
