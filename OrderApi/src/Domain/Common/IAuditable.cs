namespace Domain.Common;

/// <summary>
/// Interface for entities that track audit information.
/// </summary>
public interface IAuditable
{
    DateTime CreatedAt { get; set; }
    DateTime? UpdatedAt { get; set; }
}
