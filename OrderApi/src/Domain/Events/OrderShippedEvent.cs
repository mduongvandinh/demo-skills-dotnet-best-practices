using Domain.Common;
using Domain.ValueObjects;

namespace Domain.Events;

/// <summary>
/// Domain event raised when an order is shipped.
/// </summary>
public sealed record OrderShippedEvent(OrderId OrderId) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
