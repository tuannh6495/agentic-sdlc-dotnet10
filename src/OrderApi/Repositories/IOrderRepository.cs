using OrderApi.Models;

namespace OrderApi.Repositories;

/// <summary>Persistence contract for <see cref="Order"/> entities.</summary>
public interface IOrderRepository
{
    /// <summary>Stores a new order.</summary>
    /// <param name="order">The order to store.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    Task AddAsync(Order order, CancellationToken cancellationToken);

    /// <summary>Saves changes to an existing order.</summary>
    /// <param name="order">The order to update.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    Task UpdateAsync(Order order, CancellationToken cancellationToken);

    /// <summary>Gets an order by identifier.</summary>
    /// <param name="id">The order identifier.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>The order, or <c>null</c> if it does not exist.</returns>
    Task<Order?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>Gets all stored orders.</summary>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    Task<IReadOnlyList<Order>> ListAsync(CancellationToken cancellationToken);
}
