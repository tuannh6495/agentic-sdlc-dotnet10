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
    public async Task PlaceAsync_ValidLines_ComputesTotalAndStoresPendingOrder()
    {
        // Arrange
        var repository = Substitute.For<IOrderRepository>();
        var timeProvider = Substitute.For<TimeProvider>();
        timeProvider.GetUtcNow().Returns(Now);
        var service = new OrderService(repository, timeProvider);
        var request = new PlaceOrderRequest("customer-1",
        [
            new OrderLineRequest("sku-a", 2, 10.50m),
            new OrderLineRequest("sku-b", 1, 4.00m),
        ]);

        // Act
        var response = await service.PlaceAsync(request, CancellationToken.None);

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
        var request = new PlaceOrderRequest("customer-1", [new OrderLineRequest("sku-a", 2, decimal.MaxValue)]);

        // Act
        await Assert.ThrowsAsync<OverflowException>(() => service.PlaceAsync(request, CancellationToken.None));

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
        var result = await service.CancelAsync(order.Id, CancellationToken.None);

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
        var result = await service.CancelAsync(order.Id, CancellationToken.None);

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
        var result = await service.CancelAsync(Guid.NewGuid(), CancellationToken.None);

        // Assert
        Assert.Equal(CancelOrderResult.NotFound, result);
    }
}
