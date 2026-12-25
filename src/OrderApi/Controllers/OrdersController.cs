using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderApi.Contracts;
using OrderApi.Models;
using OrderApi.Services;

namespace OrderApi.Controllers;

/// <summary>Endpoints for placing, reading and cancelling orders.</summary>
[ApiController]
[Authorize(Policy = "OrderCustomer")]
[Route("orders")]
public class OrdersController(IOrderService orderService) : ControllerBase
{
    /// <summary>Places a new order.</summary>
    /// <param name="request">The order to place.</param>
    /// <param name="cancellationToken">Token to cancel the request.</param>
    /// <returns>The created order, with a <c>Location</c> header pointing to it.</returns>
    [HttpPost]
    [ProducesResponseType<OrderResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<OrderResponse>> Place(PlaceOrderRequest request, CancellationToken cancellationToken)
    {
        var customerId = User.FindFirst("sub")?.Value;
        if (string.IsNullOrWhiteSpace(customerId))
        {
            return Forbid();
        }

        var order = await orderService.PlaceAsync(customerId, request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
    }

    /// <summary>Gets an order by identifier when it belongs to the authenticated customer.</summary>
    /// <param name="id">The order identifier.</param>
    /// <param name="cancellationToken">Token to cancel the request.</param>
    /// <returns>The order, or 404 if it does not exist or belongs to another customer.</returns>
    [HttpGet("{id:guid}", Name = nameof(GetById))]
    [ProducesResponseType<OrderResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<OrderResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var customerId = User.FindFirst("sub")?.Value;
        if (string.IsNullOrWhiteSpace(customerId))
        {
            return Forbid();
        }

        var order = await orderService.GetAsync(id, customerId, cancellationToken);
        return order is null ? NotFound() : Ok(order);
    }

    /// <summary>Lists the authenticated customer's orders, optionally filtered by customer identifier and status.</summary>
    /// <param name="customerId">Exact, case-sensitive customer identifier; a different customer's ID returns no matches.</param>
    /// <param name="status">Exact status name, <c>Pending</c> or <c>Cancelled</c>; omit for all statuses.</param>
    /// <param name="cancellationToken">Token to cancel the request.</param>
    /// <returns>Matching orders in the order they were placed, or 400 for an invalid filter.</returns>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<OrderResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IReadOnlyList<OrderResponse>>> List([FromQuery] string? customerId, [FromQuery] string? status, CancellationToken cancellationToken)
    {
        var ownerId = User.FindFirst("sub")?.Value;
        if (string.IsNullOrWhiteSpace(ownerId))
        {
            return Forbid();
        }

        if (Request.Query.ContainsKey("customerId") && string.IsNullOrWhiteSpace(customerId))
        {
            ModelState.AddModelError(nameof(customerId), "Customer ID must not be empty.");
            return ValidationProblem(ModelState);
        }

        OrderStatus? orderStatus = status switch
        {
            nameof(OrderStatus.Pending) => OrderStatus.Pending,
            nameof(OrderStatus.Cancelled) => OrderStatus.Cancelled,
            _ => null
        };
        if (Request.Query.ContainsKey("status") && orderStatus is null)
        {
            ModelState.AddModelError(nameof(status), "Status must be Pending or Cancelled.");
            return ValidationProblem(ModelState);
        }

        var orders = await orderService.ListAsync(ownerId, customerId, orderStatus, cancellationToken);
        return Ok(orders);
    }

    /// <summary>Cancels a pending order when it belongs to the authenticated customer.</summary>
    /// <param name="id">The order identifier.</param>
    /// <param name="cancellationToken">Token to cancel the request.</param>
    /// <returns>204 when cancelled, 404 if the order does not exist or belongs to another customer, or 409 if it is not pending.</returns>
    [HttpPost("{id:guid}/cancel")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken)
    {
        var customerId = User.FindFirst("sub")?.Value;
        if (string.IsNullOrWhiteSpace(customerId))
        {
            return Forbid();
        }

        var result = await orderService.CancelAsync(id, customerId, cancellationToken);
        return result switch
        {
            CancelOrderResult.Cancelled => NoContent(),
            CancelOrderResult.NotFound => NotFound(),
            _ => Conflict(),
        };
    }
}
