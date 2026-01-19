using Application.Orders.Commands.CancelOrder;
using Application.Orders.Commands.CreateOrder;
using Application.Orders.Queries.GetOrder;
using Application.Orders.Queries.GetOrders;
using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

/// <summary>
/// API controller for order operations.
/// Follows RESTful conventions and uses MediatR for CQRS.
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Produces("application/json")]
public class OrdersController(IMediator mediator) : ControllerBase
{
    /// <summary>
    /// Gets a paginated list of orders.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(Application.Common.Models.PagedResult<OrderSummaryDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetOrders(
        [FromQuery] Guid? customerId,
        [FromQuery] string? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var query = new GetOrdersQuery(customerId, status, page, pageSize);
        var result = await mediator.Send(query, ct);
        return Ok(result);
    }

    /// <summary>
    /// Gets a specific order by ID.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetOrder(Guid id, CancellationToken ct)
    {
        var query = new GetOrderQuery(id);
        var result = await mediator.Send(query, ct);

        return result is not null
            ? Ok(result)
            : NotFound();
    }

    /// <summary>
    /// Creates a new order.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateOrder(
        [FromBody] CreateOrderRequest request,
        CancellationToken ct)
    {
        var command = new CreateOrderCommand(
            request.CustomerId,
            request.Items.Select(i => new CreateOrderItemDto(
                i.ProductId,
                i.ProductName,
                i.Quantity,
                i.UnitPrice)).ToList(),
            request.Notes);

        var result = await mediator.Send(command, ct);

        return result.Match<IActionResult>(
            id => CreatedAtAction(nameof(GetOrder), new { id }, id),
            error => BadRequest(new ProblemDetails
            {
                Title = "Bad Request",
                Detail = error.Description,
                Status = StatusCodes.Status400BadRequest,
                Extensions = { ["code"] = error.Code }
            }));
    }

    /// <summary>
    /// Cancels an existing order.
    /// </summary>
    [HttpPost("{id:guid}/cancel")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CancelOrder(
        Guid id,
        [FromBody] CancelOrderRequest request,
        CancellationToken ct)
    {
        var command = new CancelOrderCommand(id, request.Reason);
        var result = await mediator.Send(command, ct);

        if (result.IsSuccess)
            return NoContent();

        if (result.Error.Code == "Order.NotFound")
            return NotFound();

        return BadRequest(new ProblemDetails
        {
            Title = "Bad Request",
            Detail = result.Error.Description,
            Status = StatusCodes.Status400BadRequest,
            Extensions = { ["code"] = result.Error.Code }
        });
    }
}

// Request DTOs (kept separate from Application layer DTOs)
public record CreateOrderRequest(
    Guid CustomerId,
    List<CreateOrderItemRequest> Items,
    string? Notes = null);

public record CreateOrderItemRequest(
    Guid ProductId,
    string ProductName,
    int Quantity,
    decimal UnitPrice);

public record CancelOrderRequest(string Reason);
