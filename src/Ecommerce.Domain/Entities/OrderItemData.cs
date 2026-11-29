namespace Ecommerce.Domain.Entities;

// The data of an order item, given to the Order constructor: the Order creates its items (ADR 0015).
// Snapshot of the product at purchase time (ADR 0003): price and name are frozen
public readonly struct OrderItemData(int productId, string productName, decimal unitPrice, int quantity)
{
    public int ProductId { get; } = productId;
    public string ProductName { get; } = productName;
    public decimal UnitPrice { get; } = unitPrice;
    public int Quantity { get; } = quantity;
}
