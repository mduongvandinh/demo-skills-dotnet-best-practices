namespace Domain.Common;

/// <summary>
/// Marker interface for domain events.
/// Domain events represent something that happened in the domain.
/// Note: MediatR integration is handled in Application layer.
/// </summary>
public interface IDomainEvent
{
    DateTime OccurredOn { get; }
}
