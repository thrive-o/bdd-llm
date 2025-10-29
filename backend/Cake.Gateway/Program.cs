using Cake.Gateway.Models;
using Cake.Order.Ports;
using Cake.Order.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddSingleton<IOrderProjection, OrderProjection>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

/// <summary>
/// Recupera la lista degli ordini per l'utente corrente
/// </summary>
/// <returns>Lista di ordini</returns>
app.MapGet("/v1/orders", async (IOrderProjection projection, string? userId) =>
{
    if (string.IsNullOrEmpty(userId))
    {
        return Results.BadRequest("UserId è richiesto");
    }

    var orders = await projection.GetUserOrdersAsync(userId);
    var response = orders.Select(o => new OrderResponse
    {
        OrderNumber = o.OrderNumber,
        Date = o.Date,
        TotalAmount = o.TotalAmount
    });

    return Results.Ok(response);
})
.WithName("GetOrders")
.WithTags("Orders")
.Produces<IEnumerable<OrderResponse>>(200)
.Produces(400);

/// <summary>
/// Recupera tutti gli ordini del sistema (solo admin)
/// </summary>
/// <returns>Lista di tutti gli ordini con informazioni admin</returns>
app.MapGet("/v1/orders/admin", async (IOrderProjection projection) =>
{
    var orders = await projection.GetAllOrdersAsync();
    var response = orders.Select(o => new AdminOrderResponse
    {
        OrderNumber = o.OrderNumber,
        UserId = o.UserId,
        Date = o.Date,
        TotalAmount = o.TotalAmount
    });

    return Results.Ok(response);
})
.WithName("GetAllOrders")
.WithTags("Orders")
.Produces<IEnumerable<AdminOrderResponse>>(200);

app.Run();

