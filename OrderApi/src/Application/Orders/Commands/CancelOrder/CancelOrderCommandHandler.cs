using Application.Common.Interfaces;
using Domain.Common;
using Domain.Errors;
using Domain.ValueObjects;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Orders.Commands.CancelOrder;

/// <summary>
/// Handler for CancelOrderCommand.
/// </summary>
public sealed class CancelOrderCommandHandler(
    IOrderRepository orderRepository,
    IUnitOfWork unitOfWork,
    ILogger<CancelOrderCommandHandler> logger)
    : IRequestHandler<CancelOrderCommand, Result>
{
    public async Task<Result> Handle(
        CancelOrderCommand request,
        CancellationToken ct)
    {
        var order = await orderRepository.GetByIdAsync(new OrderId(request.OrderId), ct);

        if (order is null)
            return OrderErrors.NotFound;

        logger.LogInformation(
            "Cancelling order {OrderId} with reason: {Reason}",
            request.OrderId,
            request.Reason);

        var result = order.Cancel(request.Reason);

        if (result.IsFailure)
            return result;

        await unitOfWork.SaveChangesAsync(ct);

        logger.LogInformation("Order {OrderId} cancelled successfully", request.OrderId);

        return Result.Success();
    }
}
