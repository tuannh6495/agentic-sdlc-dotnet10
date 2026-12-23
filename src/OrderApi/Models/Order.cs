namespace OrderApi.Models;

/// <summary>Lifecycle state of an order.</summary>
public enum OrderStatus
{
    /// <summary>The order was placed and can still be cancelled.</summary>
    Pending,

    /// <summary>The order was cancelled and cannot change again.</summary>
    Cancelled
}

/// <summary>A customer order with its lines and lifecycle status.</summary>
public sealed class Order
{
    /// <summary>Creates a new pending order.</summary>
    /// <param name="id">Unique order identifier.</param>
    /// <param name="customerId">Identifier of the customer who placed the order.</param>
    /// <param name="lines">Product lines; must contain at least one entry.</param>
    /// <param name="createdAt">Time the order was placed.</param>
    public Order(Guid id, string customerId, IReadOnlyList<OrderLine> lines, DateTimeOffset createdAt)
    {
        Id = id;
        CustomerId = customerId;
        Lines = lines;
        CreatedAt = createdAt;
    }

    /// <summary>Gets the unique order identifier.</summary>
    public Guid Id { get; }

    /// <summary>Gets the identifier of the customer who placed the order.</summary>
    public string CustomerId { get; }

    /// <summary>Gets the product lines of the order.</summary>
    public IReadOnlyList<OrderLine> Lines { get; }

    /// <summary>Gets the time the order was placed.</summary>
    public DateTimeOffset CreatedAt { get; }

    /// <summary>Gets the current lifecycle status.</summary>
    public OrderStatus Status { get; private set; } = OrderStatus.Pending;

    /// <summary>Gets the order total in currency units, computed from the lines.</summary>
    public decimal Total => Lines.Sum(line => line.Quantity * line.UnitPrice);

    /// <summary>Cancels the order if it is still pending.</summary>
    /// <returns><c>true</c> if the order was cancelled; <c>false</c> if it was already cancelled.</returns>
    public bool Cancel()
    {
        if (Status != OrderStatus.Pending)
        {
            return false;
        }

        Status = OrderStatus.Cancelled;
        return true;
    }
}

/// <summary>A single product line within an order.</summary>
/// <param name="ProductId">Identifier of the ordered product.</param>
/// <param name="Quantity">Number of units ordered; always at least one.</param>
/// <param name="UnitPrice">Price per unit; never negative.</param>
public sealed record OrderLine(string ProductId, int Quantity, decimal UnitPrice);
