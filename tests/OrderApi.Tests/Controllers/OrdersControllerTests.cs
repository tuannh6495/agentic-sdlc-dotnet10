using System.Security.Claims;
using Microsoft.AspNetCore.Http;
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
        service.GetAsync(Arg.Any<Guid>(), "customer-1", Arg.Any<CancellationToken>()).Returns(Task.FromResult<OrderResponse?>(null));
        var controller = CreateController(service);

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
        service.CancelAsync(orderId, "customer-1", Arg.Any<CancellationToken>()).Returns(CancelOrderResult.NotCancellable);
        var controller = CreateController(service);

        // Act
        var result = await controller.Cancel(orderId, CancellationToken.None);

        // Assert
        Assert.IsType<ConflictResult>(result);
    }

    private static OrdersController CreateController(IOrderService service)
    {
        var controller = new OrdersController(service);
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity([new Claim("sub", "customer-1")], "Test"))
            }
        };
        return controller;
    }
}
