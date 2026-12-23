using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using OrderApi.Contracts;
using OrderApi.Controllers;
using OrderApi.Services;
using Xunit;

namespace OrderApi.Tests.Controllers;

public class OrdersControllerTests
{
    [Fact]
    public async Task GetById_UnknownOrder_ReturnsNotFound()
    {
        // Arrange
        var service = Substitute.For<IOrderService>();
        service.GetAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns(Task.FromResult<OrderResponse?>(null));
        var controller = new OrdersController(service);

        // Act
        var result = await controller.GetById(Guid.NewGuid(), CancellationToken.None);

        // Assert
        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task Cancel_OrderNotPending_ReturnsConflict()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var service = Substitute.For<IOrderService>();
        service.CancelAsync(orderId, Arg.Any<CancellationToken>()).Returns(CancelOrderResult.NotCancellable);
        var controller = new OrdersController(service);

        // Act
        var result = await controller.Cancel(orderId, CancellationToken.None);

        // Assert
        Assert.IsType<ConflictResult>(result);
    }
}
