using Domain.Common;
using Domain.ValueObjects;

namespace Domain.Events;

/// <summary>
/// Domain event raised when a new order is created.
/// </summary>
public sealed record OrderCreatedEvent(OrderId OrderId, CustomerId CustomerId) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
