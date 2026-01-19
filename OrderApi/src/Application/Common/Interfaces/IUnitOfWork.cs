namespace Application.Common.Interfaces;

/// <summary>
/// Unit of Work interface for coordinating repository operations.
/// </summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
