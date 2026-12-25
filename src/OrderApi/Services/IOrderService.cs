using OrderApi.Contracts;
using OrderApi.Models;
using OrderApi.Repositories;

namespace OrderApi.Services;

/// <summary>Result of a cancel request.</summary>
public enum CancelOrderResult
{
    /// <summary>The order was pending and is now cancelled.</summary>
    Cancelled,

    /// <summary>No order exists with the given identifier.</summary>
    NotFound,

    /// <summary>The order is not pending, so it cannot be cancelled.</summary>
    NotCancellable
}

/// <summary>Business operations for orders.</summary>
public interface IOrderService
{
    /// <summary>Places a new pending order.</summary>
    /// <param name="customerId">Authenticated subject that owns the order.</param>
    /// <param name="request">The order to place.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>The created order.</returns>
    Task<OrderResponse> PlaceAsync(string customerId, PlaceOrderRequest request, CancellationToken cancellationToken);

    /// <summary>Gets an order by identifier when it belongs to the customer.</summary>
    /// <param name="id">The order identifier.</param>
    /// <param name="customerId">Authenticated subject that owns the order.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>The order, or <c>null</c> if it does not exist or belongs to another customer.</returns>
    Task<OrderResponse?> GetAsync(Guid id, string customerId, CancellationToken cancellationToken);

    /// <summary>Gets the customer's orders, optionally filtered by customer identifier and status.</summary>
    /// <param name="ownerId">Authenticated subject whose orders are returned.</param>
    /// <param name="customerId">Optional customer identifier filter.</param>
    /// <param name="status">Order status to match, or <c>null</c> for all statuses.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>Orders in the order they were placed.</returns>
    Task<IReadOnlyList<OrderResponse>> ListAsync(string ownerId, string? customerId, OrderStatus? status, CancellationToken cancellationToken);

    /// <summary>Cancels a pending order when it belongs to the customer.</summary>
    /// <param name="id">The order identifier.</param>
    /// <param name="customerId">Authenticated subject that owns the order.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>The outcome of the cancel request; foreign and unknown orders are both not found.</returns>
    Task<CancelOrderResult> CancelAsync(Guid id, string customerId, CancellationToken cancellationToken);
}
