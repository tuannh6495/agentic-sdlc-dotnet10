using NSubstitute;
using OrderApi.Contracts;
using OrderApi.Models;
using OrderApi.Repositories;
using OrderApi.Services;
using Xunit;

namespace OrderApi.Tests.Services;

public class OrderServiceTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 23, 9, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task ListAsync_StatusAndCustomer_ReturnsMatchingOrders()
    {
        // Arrange
        var repository = Substitute.For<IOrderRepository>();
        var cancelled = new Order(Guid.NewGuid(), "customer-1", [new OrderLine("sku", 1, 5m)], Now);
        cancelled.Cancel();
        var other = new Order(Guid.NewGuid(), "customer-2", [new OrderLine("sku", 1, 5m)], Now);
        other.Cancel();
        var pending = new Order(Guid.NewGuid(), "customer-1", [new OrderLine("sku", 1, 5m)], Now);
        repository.ListAsync(Arg.Any<CancellationToken>()).Returns(new List<Order> { pending, cancelled, other });
        var service = new OrderService(repository, Substitute.For<TimeProvider>());

        // Act
        var result = await service.ListAsync("customer-1", "customer-1", OrderStatus.Cancelled, CancellationToken.None);

        // Assert
        Assert.Equal(cancelled.Id, Assert.Single(result).Id);
    }

    [Theory]
    [InlineData(null, 1)]
    [InlineData("customer-1", 1)]
    [InlineData("Customer-1", 0)]
    [InlineData("missing", 0)]
    public async Task ListAsync_CustomerFilter_ReturnsExactMatches(string? customerId, int expectedCount)
    {
        // Arrange
        var repository = Substitute.For<IOrderRepository>();
        var orders = new List<Order>
        {
            new(Guid.NewGuid(), "customer-1", [new OrderLine("sku", 1, 5m)], Now),
            new(Guid.NewGuid(), "Customer-1", [new OrderLine("sku", 1, 5m)], Now),
            new(Guid.NewGuid(), "customer-2", [new OrderLine("sku", 1, 5m)], Now)
        };
        using var cancellation = new CancellationTokenSource();
        repository.ListAsync(cancellation.Token).Returns(orders);
        var service = new OrderService(repository, Substitute.For<TimeProvider>());

        // Act
        var result = await service.ListAsync("customer-1", customerId, null, cancellation.Token);

        // Assert
        Assert.Equal(expectedCount, result.Count);
        if (customerId is not null)
        {
            Assert.All(result, order => Assert.Equal(customerId, order.CustomerId));
        }
        await repository.Received(1).ListAsync(cancellation.Token);
    }

    [Fact]
    public async Task PlaceAsync_ValidLines_ComputesTotalAndStoresPendingOrder()
    {
        // Arrange
        var repository = Substitute.For<IOrderRepository>();
        var timeProvider = Substitute.For<TimeProvider>();
        timeProvider.GetUtcNow().Returns(Now);
        var service = new OrderService(repository, timeProvider);
        var request = new PlaceOrderRequest(
        [
            new OrderLineRequest("sku-a", 2, 10.50m),
            new OrderLineRequest("sku-b", 1, 4.00m),
        ]);

        // Act
        var response = await service.PlaceAsync("customer-1", request, CancellationToken.None);

        // Assert
        Assert.Equal(25.00m, response.Total);
        Assert.Equal("Pending", response.Status);
        Assert.Equal(Now, response.CreatedAt);
        await repository.Received(1).AddAsync(
            Arg.Is<Order>(order => order.Total == 25.00m && order.Status == OrderStatus.Pending),
            CancellationToken.None);
    }

    [Fact]
    public async Task PlaceAsync_OverflowingTotal_DoesNotStoreOrder()
    {
        // Arrange
        var repository = Substitute.For<IOrderRepository>();
        var service = new OrderService(repository, Substitute.For<TimeProvider>());
        var request = new PlaceOrderRequest([new OrderLineRequest("sku-a", 2, decimal.MaxValue)]);

        // Act
        await Assert.ThrowsAsync<OverflowException>(() => service.PlaceAsync("customer-1", request, CancellationToken.None));

        // Assert
        await repository.DidNotReceive().AddAsync(Arg.Any<Order>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CancelAsync_PendingOrder_CancelsAndSavesOrder()
    {
        // Arrange
        var order = new Order(Guid.NewGuid(), "customer-1", [new OrderLine("sku-a", 1, 5m)], Now);
        var repository = Substitute.For<IOrderRepository>();
        repository.GetByIdAsync(order.Id, Arg.Any<CancellationToken>()).Returns(order);
        var service = new OrderService(repository, Substitute.For<TimeProvider>());

        // Act
        var result = await service.CancelAsync(order.Id, "customer-1", CancellationToken.None);

        // Assert
        Assert.Equal(CancelOrderResult.Cancelled, result);
        Assert.Equal(OrderStatus.Cancelled, order.Status);
        await repository.Received(1).UpdateAsync(order, CancellationToken.None);
    }

    [Fact]
    public async Task CancelAsync_AlreadyCancelledOrder_ReturnsNotCancellableWithoutSaving()
    {
        // Arrange
        var order = new Order(Guid.NewGuid(), "customer-1", [new OrderLine("sku-a", 1, 5m)], Now);
        order.Cancel();
        var repository = Substitute.For<IOrderRepository>();
        repository.GetByIdAsync(order.Id, Arg.Any<CancellationToken>()).Returns(order);
        var service = new OrderService(repository, Substitute.For<TimeProvider>());

        // Act
        var result = await service.CancelAsync(order.Id, "customer-1", CancellationToken.None);

        // Assert
        Assert.Equal(CancelOrderResult.NotCancellable, result);
        await repository.DidNotReceive().UpdateAsync(Arg.Any<Order>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CancelAsync_UnknownOrder_ReturnsNotFound()
    {
        // Arrange
        var repository = Substitute.For<IOrderRepository>();
        repository.GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns(Task.FromResult<Order?>(null));
        var service = new OrderService(repository, Substitute.For<TimeProvider>());

        // Act
        var result = await service.CancelAsync(Guid.NewGuid(), "customer-1", CancellationToken.None);

        // Assert
        Assert.Equal(CancelOrderResult.NotFound, result);
    }

    [Fact]
    public async Task GetAsync_ForeignOrder_ReturnsNull()
    {
        // Arrange
        var order = new Order(Guid.NewGuid(), "alice", [new OrderLine("sku", 1, 5m)], Now);
        var repository = Substitute.For<IOrderRepository>();
        repository.GetByIdAsync(order.Id, Arg.Any<CancellationToken>()).Returns(order);
        var service = new OrderService(repository, Substitute.For<TimeProvider>());

        // Act
        var result = await service.GetAsync(order.Id, "bob", CancellationToken.None);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task CancelAsync_ForeignOrder_ReturnsNotFoundWithoutMutation()
    {
        // Arrange
        var order = new Order(Guid.NewGuid(), "alice", [new OrderLine("sku", 1, 5m)], Now);
        var repository = Substitute.For<IOrderRepository>();
        repository.GetByIdAsync(order.Id, Arg.Any<CancellationToken>()).Returns(order);
        var service = new OrderService(repository, Substitute.For<TimeProvider>());

        // Act
        var result = await service.CancelAsync(order.Id, "bob", CancellationToken.None);

        // Assert
        Assert.Equal(CancelOrderResult.NotFound, result);
        Assert.Equal(OrderStatus.Pending, order.Status);
        await repository.DidNotReceive().UpdateAsync(Arg.Any<Order>(), Arg.Any<CancellationToken>());
    }
}
