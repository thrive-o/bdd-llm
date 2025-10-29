using Cake.Order.Domain.Commands;
using Cake.Order.Domain.Events;
using Cake.Order.Ports;

namespace Cake.Order.Domain.Services;

public class OrderService
{
    private readonly IOrderRepo _orderRepo;

    public OrderService(IOrderRepo orderRepo)
    {
        _orderRepo = orderRepo;
    }

    public async Task<OrdersRetrievedEvent> HandleAsync(GetUserOrdersCommand command)
    {
        var orders = await _orderRepo.GetOrdersByUserIdAsync(command.UserId);

        var orderDtos = orders.Select(o => new OrderDto(
            o.OrderNumber,
            o.Date,
            o.TotalAmount
        ));

        return new OrdersRetrievedEvent(command.UserId, orderDtos);
    }

    public async Task<AllOrdersRetrievedEvent> HandleAsync(GetAllOrdersCommand command)
    {
        var orders = await _orderRepo.GetAllOrdersAsync();

        var orderDtos = orders.Select(o => new AdminOrderDto(
            o.OrderNumber,
            o.UserId,
            o.Date,
            o.TotalAmount
        ));

        return new AllOrdersRetrievedEvent(command.AdminUserId, orderDtos);
    }
}

