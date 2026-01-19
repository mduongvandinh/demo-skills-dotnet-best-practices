using Domain.Common;
using MediatR;

namespace Application.Orders.Commands.CreateOrder;

/// <summary>
/// Command to create a new order.
/// Commands represent intent to change system state.
/// </summary>
public sealed record CreateOrderCommand(
    Guid CustomerId,
    List<CreateOrderItemDto> Items,
    string? Notes = null) : IRequest<Result<Guid>>;

public sealed record CreateOrderItemDto(
    Guid ProductId,
    string ProductName,
    int Quantity,
    decimal UnitPrice);
