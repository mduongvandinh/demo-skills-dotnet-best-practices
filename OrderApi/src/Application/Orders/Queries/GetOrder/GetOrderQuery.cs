using MediatR;

namespace Application.Orders.Queries.GetOrder;

/// <summary>
/// Query to get a single order by ID.
/// Queries are read-only and return data.
/// </summary>
public sealed record GetOrderQuery(Guid OrderId) : IRequest<OrderDto?>;

/// <summary>
/// Order data transfer object.
/// Used for returning order data from queries.
/// </summary>
public sealed record OrderDto(
    Guid Id,
    Guid CustomerId,
    string Status,
    decimal TotalAmount,
    string Currency,
    string? Notes,
    DateTime CreatedAt,
    IReadOnlyList<OrderItemDto> Items);

public sealed record OrderItemDto(
    Guid Id,
    Guid ProductId,
    string ProductName,
    int Quantity,
    decimal UnitPrice,
    decimal Subtotal);
