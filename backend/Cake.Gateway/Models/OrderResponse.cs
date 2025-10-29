namespace Cake.Gateway.Models;

/// <summary>
/// Rappresenta un ordine nella lista ordini
/// </summary>
public record OrderResponse
{
    /// <summary>
    /// Numero identificativo dell'ordine
    /// </summary>
    public required string OrderNumber { get; init; }

    /// <summary>
    /// Data dell'ordine
    /// </summary>
    public required DateTime Date { get; init; }

    /// <summary>
    /// Importo totale dell'ordine
    /// </summary>
    public required decimal TotalAmount { get; init; }
}

/// <summary>
/// Rappresenta un ordine nella lista admin con informazioni aggiuntive
/// </summary>
public record AdminOrderResponse
{
    /// <summary>
    /// Numero identificativo dell'ordine
    /// </summary>
    public required string OrderNumber { get; init; }

    /// <summary>
    /// ID utente proprietario dell'ordine
    /// </summary>
    public required string UserId { get; init; }

    /// <summary>
    /// Data dell'ordine
    /// </summary>
    public required DateTime Date { get; init; }

    /// <summary>
    /// Importo totale dell'ordine
    /// </summary>
    public required decimal TotalAmount { get; init; }
}
