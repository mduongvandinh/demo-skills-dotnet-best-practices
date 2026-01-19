using Domain.Common;
using Domain.ValueObjects;

namespace Domain.Events;

/// <summary>
/// Domain event raised when an order is confirmed.
/// </summary>
public sealed record OrderConfirmedEvent(OrderId OrderId) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
