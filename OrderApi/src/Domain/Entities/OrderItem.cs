using Domain.Common;
using Domain.ValueObjects;

namespace Domain.Entities;

/// <summary>
/// Order item entity - child of Order aggregate.
/// Cannot be created or modified outside of the Order aggregate.
/// </summary>
public sealed class OrderItem : Entity<Guid>
{
    public ProductId ProductId { get; private set; }
    public string ProductName { get; private set; } = null!;
    public int Quantity { get; private set; }
    public Money UnitPrice { get; private set; } = null!;
    public Money Subtotal => UnitPrice * Quantity;

    private OrderItem() { } // EF Core

    internal OrderItem(ProductId productId, string productName, int quantity, Money unitPrice)
        : base(Guid.NewGuid())
    {
        ProductId = productId;
        ProductName = productName;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }

    internal void IncreaseQuantity(int amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be positive", nameof(amount));

        Quantity += amount;
    }

    internal void DecreaseQuantity(int amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be positive", nameof(amount));

        if (Quantity - amount < 0)
            throw new InvalidOperationException("Cannot decrease quantity below zero");

        Quantity -= amount;
    }
}
