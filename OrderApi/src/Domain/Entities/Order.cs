using Domain.Common;
using Domain.Errors;
using Domain.Events;
using Domain.ValueObjects;

namespace Domain.Entities;

/// <summary>
/// Order aggregate root.
/// All modifications to order and its items must go through this class.
/// </summary>
public sealed class Order : AggregateRoot<OrderId>, IAuditable
{
    private readonly List<OrderItem> _items = [];

    public CustomerId CustomerId { get; private set; }
    public OrderStatus Status { get; private set; }
    public Money TotalAmount { get; private set; } = null!;
    public string? Notes { get; private set; }

    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    private Order() { } // EF Core

    private Order(OrderId id, CustomerId customerId, Currency currency) : base(id)
    {
        CustomerId = customerId;
        Status = OrderStatus.Pending;
        TotalAmount = Money.Zero(currency);
    }

    /// <summary>
    /// Factory method to create a new order.
    /// Ensures the order is always in a valid state.
    /// </summary>
    public static Result<Order> Create(CustomerId customerId, Currency currency = Currency.USD)
    {
        if (customerId == CustomerId.Empty)
            return Result.Failure<Order>(OrderErrors.InvalidCustomerId);

        var order = new Order(OrderId.New(), customerId, currency);
        order.AddDomainEvent(new OrderCreatedEvent(order.Id, customerId));

        return Result.Success(order);
    }

    /// <summary>
    /// Adds an item to the order.
    /// Only allowed when order is in Pending status.
    /// </summary>
    public Result AddItem(ProductId productId, string productName, int quantity, Money unitPrice)
    {
        if (Status != OrderStatus.Pending)
            return OrderErrors.CannotModifyNonPendingOrder;

        if (quantity <= 0)
            return OrderErrors.InvalidQuantity;

        var existingItem = _items.FirstOrDefault(i => i.ProductId == productId);
        if (existingItem is not null)
        {
            existingItem.IncreaseQuantity(quantity);
        }
        else
        {
            _items.Add(new OrderItem(productId, productName, quantity, unitPrice));
        }

        RecalculateTotal();
        return Result.Success();
    }

    /// <summary>
    /// Removes an item from the order.
    /// </summary>
    public Result RemoveItem(ProductId productId)
    {
        if (Status != OrderStatus.Pending)
            return OrderErrors.CannotModifyNonPendingOrder;

        var item = _items.FirstOrDefault(i => i.ProductId == productId);
        if (item is null)
            return OrderErrors.ItemNotFound;

        _items.Remove(item);
        RecalculateTotal();
        return Result.Success();
    }

    /// <summary>
    /// Confirms the order for processing.
    /// </summary>
    public Result Confirm()
    {
        if (Status != OrderStatus.Pending)
            return OrderErrors.CannotConfirmNonPendingOrder;

        if (_items.Count == 0)
            return OrderErrors.CannotConfirmEmptyOrder;

        Status = OrderStatus.Confirmed;
        AddDomainEvent(new OrderConfirmedEvent(Id));
        return Result.Success();
    }

    /// <summary>
    /// Cancels the order.
    /// </summary>
    public Result Cancel(string reason)
    {
        if (Status == OrderStatus.Shipped)
            return OrderErrors.CannotCancelShippedOrder;

        if (Status == OrderStatus.Cancelled)
            return OrderErrors.OrderAlreadyCancelled;

        Status = OrderStatus.Cancelled;
        Notes = reason;
        AddDomainEvent(new OrderCancelledEvent(Id, reason));
        return Result.Success();
    }

    /// <summary>
    /// Marks the order as shipped.
    /// </summary>
    public Result Ship()
    {
        if (Status != OrderStatus.Confirmed)
            return OrderErrors.CannotShipUnconfirmedOrder;

        Status = OrderStatus.Shipped;
        AddDomainEvent(new OrderShippedEvent(Id));
        return Result.Success();
    }

    private void RecalculateTotal()
    {
        var currency = TotalAmount.Currency;
        TotalAmount = _items.Count == 0
            ? Money.Zero(currency)
            : _items.Aggregate(
                Money.Zero(currency),
                (total, item) => total + item.Subtotal);
    }
}

public enum OrderStatus
{
    Pending,
    Confirmed,
    Shipped,
    Cancelled
}
