using Application.Common.Interfaces;
using Domain.ValueObjects;
using MediatR;

namespace Application.Orders.Queries.GetOrder;

/// <summary>
/// Handler for GetOrderQuery.
/// </summary>
public sealed class GetOrderQueryHandler(IOrderRepository orderRepository)
    : IRequestHandler<GetOrderQuery, OrderDto?>
{
    public async Task<OrderDto?> Handle(
        GetOrderQuery request,
        CancellationToken ct)
    {
        var order = await orderRepository.GetByIdWithItemsAsync(
            new OrderId(request.OrderId),
            ct);

        if (order is null)
            return null;

        return new OrderDto(
            order.Id.Value,
            order.CustomerId.Value,
            order.Status.ToString(),
            order.TotalAmount.Amount,
            order.TotalAmount.Currency.ToString(),
            order.Notes,
            order.CreatedAt,
            order.Items.Select(i => new OrderItemDto(
                i.Id,
                i.ProductId.Value,
                i.ProductName,
                i.Quantity,
                i.UnitPrice.Amount,
                i.Subtotal.Amount)).ToList());
    }
}
