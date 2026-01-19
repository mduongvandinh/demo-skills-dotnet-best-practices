namespace Domain.ValueObjects;

/// <summary>
/// Strongly-typed ID for Order aggregate.
/// Using record struct for value semantics and zero allocations.
/// </summary>
public readonly record struct OrderId(Guid Value)
{
    public static OrderId New() => new(Guid.NewGuid());
    public static OrderId Empty => new(Guid.Empty);

    public override string ToString() => Value.ToString();
}
