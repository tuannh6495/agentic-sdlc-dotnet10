using System.ComponentModel.DataAnnotations;

namespace OrderApi.Contracts;

/// <summary>Request body for placing an order.</summary>
/// <param name="CustomerId">Identifier of the customer placing the order.</param>
/// <param name="Lines">Product lines; at least one is required.</param>
public sealed record PlaceOrderRequest(
    [Required] string CustomerId,
    [Required, MinLength(1)] IReadOnlyList<OrderLineRequest> Lines) : IValidatableObject
{
    /// <summary>Validates that order lines are present and their total can be represented.</summary>
    /// <param name="validationContext">The validation context.</param>
    /// <returns>Validation errors for invalid lines or an overflowing total.</returns>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Lines.Any(line => line is null))
        {
            return [new ValidationResult("Order lines cannot contain null entries.", [nameof(Lines)])];
        }

        try
        {
            _ = Lines.Sum(line => line.Quantity * line.UnitPrice);
        }
        catch (OverflowException)
        {
            return [new ValidationResult("The order total is too large.", [nameof(Lines)])];
        }

        return [];
    }
}

/// <summary>A product line in a place-order request.</summary>
/// <param name="ProductId">Identifier of the product to order.</param>
/// <param name="Quantity">Number of units; must be at least one.</param>
/// <param name="UnitPrice">Price per unit; must not be negative.</param>
public sealed record OrderLineRequest(
    [Required] string ProductId,
    [Range(1, int.MaxValue)] int Quantity,
    [Range(0, double.MaxValue)] decimal UnitPrice);

/// <summary>Order returned by the API.</summary>
/// <param name="Id">Unique order identifier.</param>
/// <param name="CustomerId">Identifier of the customer who placed the order.</param>
/// <param name="Status">Lifecycle status: <c>Pending</c> or <c>Cancelled</c>.</param>
/// <param name="Total">Order total, computed from the lines.</param>
/// <param name="CreatedAt">Time the order was placed.</param>
/// <param name="Lines">Product lines of the order.</param>
public sealed record OrderResponse(
    Guid Id,
    string CustomerId,
    string Status,
    decimal Total,
    DateTimeOffset CreatedAt,
    IReadOnlyList<OrderLineResponse> Lines);

/// <summary>A product line in an order response.</summary>
/// <param name="ProductId">Identifier of the ordered product.</param>
/// <param name="Quantity">Number of units ordered.</param>
/// <param name="UnitPrice">Price per unit.</param>
public sealed record OrderLineResponse(string ProductId, int Quantity, decimal UnitPrice);
