using Application.Common.Interfaces;
using Application.Common.Models;
using Domain.Entities;
using Domain.ValueObjects;
using MediatR;

namespace Application.Orders.Queries.GetOrders;

/// <summary>
/// Handler for GetOrdersQuery.
/// </summary>
public sealed class GetOrdersQueryHandler(IOrderRepository orderRepository)
    : IRequestHandler<GetOrdersQuery, PagedResult<OrderSummaryDto>>
{
    public async Task<PagedResult<OrderSummaryDto>> Handle(
        GetOrdersQuery request,
        CancellationToken ct)
    {
        // Get all orders (in real app, this would be optimized with pagination at DB level)
        var orders = request.CustomerId.HasValue
            ? await orderRepository.GetByCustomerIdAsync(new CustomerId(request.CustomerId.Value), ct)
            : await orderRepository.GetAllAsync(ct);

        // Filter by status if specified
        if (!string.IsNullOrWhiteSpace(request.Status) &&
            Enum.TryParse<OrderStatus>(request.Status, true, out var status))
        {
            orders = orders.Where(o => o.Status == status).ToList();
        }

        var totalCount = orders.Count;

        // Apply pagination
        var items = orders
            .OrderByDescending(o => o.CreatedAt)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(o => new OrderSummaryDto(
                o.Id.Value,
                o.CustomerId.Value,
                o.Status.ToString(),
                o.TotalAmount.Amount,
                o.Items.Count,
                o.CreatedAt))
            .ToList();

        return new PagedResult<OrderSummaryDto>(
            items,
            request.Page,
            request.PageSize,
            totalCount);
    }
}
