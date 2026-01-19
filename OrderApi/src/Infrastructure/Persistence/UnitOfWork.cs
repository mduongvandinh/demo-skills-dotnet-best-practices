using Application.Common.Interfaces;
using Domain.Common;
using MediatR;

namespace Infrastructure.Persistence;

/// <summary>
/// Unit of Work implementation.
/// Coordinates saving changes and dispatching domain events.
/// </summary>
public class UnitOfWork(ApplicationDbContext context, IMediator mediator) : IUnitOfWork
{
    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        // Get all domain events before saving
        var aggregates = context.ChangeTracker
            .Entries<AggregateRoot<object>>()
            .Where(e => e.Entity.DomainEvents.Count > 0)
            .Select(e => e.Entity)
            .ToList();

        var domainEvents = aggregates
            .SelectMany(a => a.DomainEvents)
            .ToList();

        // Clear events from entities
        foreach (var aggregate in aggregates)
        {
            aggregate.ClearDomainEvents();
        }

        // Save changes
        var result = await context.SaveChangesAsync(ct);

        // Dispatch domain events after successful save
        foreach (var domainEvent in domainEvents)
        {
            await mediator.Publish(domainEvent, ct);
        }

        return result;
    }
}
