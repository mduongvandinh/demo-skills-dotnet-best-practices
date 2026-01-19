using Application.Common.Models;
using MediatR;

namespace Application.Orders.Queries.GetOrders;

/// <summary>
/// Query to get a paginated list of orders.
/// </summary>
public sealed record GetOrdersQuery(
    Guid? CustomerId = null,
    string? Status = null,
    int Page = 1,
    int PageSize = 20) : IRequest<PagedResult<OrderSummaryDto>>;

/// <summary>
/// Order summary DTO for list views.
/// </summary>
public sealed record OrderSummaryDto(
    Guid Id,
    Guid CustomerId,
    string Status,
    decimal TotalAmount,
    int ItemCount,
    DateTime CreatedAt);
