using Application.Common.Interfaces;
using Domain.Common;
using Domain.Entities;
using Domain.ValueObjects;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Orders.Commands.CreateOrder;

/// <summary>
/// Handler for CreateOrderCommand.
/// Orchestrates the order creation using domain model.
/// </summary>
public sealed class CreateOrderCommandHandler(
    IOrderRepository orderRepository,
    IUnitOfWork unitOfWork,
    ILogger<CreateOrderCommandHandler> logger)
    : IRequestHandler<CreateOrderCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(
        CreateOrderCommand request,
        CancellationToken ct)
    {
        logger.LogInformation(
            "Creating order for customer {CustomerId} with {ItemCount} items",
            request.CustomerId,
            request.Items.Count);

        // Create order using domain factory method
        var orderResult = Order.Create(new CustomerId(request.CustomerId));

        if (orderResult.IsFailure)
            return Result.Failure<Guid>(orderResult.Error);

        var order = orderResult.Value;

        // Add items to order
        foreach (var item in request.Items)
        {
            var moneyResult = Money.Create(item.UnitPrice, Currency.USD);
            if (moneyResult.IsFailure)
                return Result.Failure<Guid>(moneyResult.Error);

            var addItemResult = order.AddItem(
                new ProductId(item.ProductId),
                item.ProductName,
                item.Quantity,
                moneyResult.Value);

            if (addItemResult.IsFailure)
                return Result.Failure<Guid>(addItemResult.Error);
        }

        // Persist order
        await orderRepository.AddAsync(order, ct);
        await unitOfWork.SaveChangesAsync(ct);

        logger.LogInformation(
            "Order {OrderId} created successfully",
            order.Id);

        return Result.Success(order.Id.Value);
    }
}
