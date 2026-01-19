using Domain.Common;
using MediatR;

namespace Application.Orders.Commands.CancelOrder;

/// <summary>
/// Command to cancel an existing order.
/// </summary>
public sealed record CancelOrderCommand(
    Guid OrderId,
    string Reason) : IRequest<Result>;
