using OrderApi.Contracts;
using OrderApi.Models;
using OrderApi.Repositories;

namespace OrderApi.Services;

/// <inheritdoc cref="IOrderService" />
public sealed class OrderService(IOrderRepository repository, TimeProvider timeProvider) : IOrderService
{
    /// <inheritdoc />
    public async Task<OrderResponse> PlaceAsync(PlaceOrderRequest request, CancellationToken cancellationToken)
    {
        var lines = request.Lines
            .Select(line => new OrderLine(line.ProductId, line.Quantity, line.UnitPrice))
            .ToList();

        var order = new Order(Guid.NewGuid(), request.CustomerId, lines, timeProvider.GetUtcNow());
        var response = ToResponse(order);
        await repository.AddAsync(order, cancellationToken);
        return response;
    }

    /// <inheritdoc />
    public async Task<OrderResponse?> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        var order = await repository.GetByIdAsync(id, cancellationToken);
        return order is null ? null : ToResponse(order);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<OrderResponse>> ListAsync(string? customerId, OrderStatus? status, CancellationToken cancellationToken)
    {
        var orders = await repository.ListAsync(cancellationToken);
        return orders
            .Where(order => customerId is null || string.Equals(order.CustomerId, customerId, StringComparison.Ordinal))
            .Where(order => status is null || order.Status == status)
            .Select(ToResponse)
            .ToList();
    }

    /// <inheritdoc />
    public async Task<CancelOrderResult> CancelAsync(Guid id, CancellationToken cancellationToken)
    {
        var order = await repository.GetByIdAsync(id, cancellationToken);
        if (order is null)
        {
            return CancelOrderResult.NotFound;
        }

        if (!order.Cancel())
        {
            return CancelOrderResult.NotCancellable;
        }

        await repository.UpdateAsync(order, cancellationToken);
        return CancelOrderResult.Cancelled;
    }

    private static OrderResponse ToResponse(Order order) =>
        new(
            order.Id,
            order.CustomerId,
            order.Status.ToString(),
            order.Total,
            order.CreatedAt,
            order.Lines
                .Select(line => new OrderLineResponse(line.ProductId, line.Quantity, line.UnitPrice))
                .ToList());
}
