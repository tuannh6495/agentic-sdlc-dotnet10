using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using OrderApi.Controllers;

namespace OrderApi.Tests.Controllers;

public class OrdersHttpTests
{
    [Theory]
    [InlineData("{\"customerId\":\"c\",\"lines\":null}")]
    [InlineData("{\"customerId\":\"c\",\"lines\":[]}")]
    [InlineData("{\"customerId\":\"c\",\"lines\":[null]}")]
    [InlineData("{\"customerId\":\"c\",\"lines\":[{\"productId\":\"a\",\"quantity\":0,\"unitPrice\":5}]}")]
    [InlineData("{\"customerId\":\"c\",\"lines\":[{\"productId\":\"a\",\"quantity\":1,\"unitPrice\":-1}]}")]
    [InlineData("{\"customerId\":\"c\",\"lines\":[{\"productId\":\"a\",\"quantity\":2,\"unitPrice\":79228162514264337593543950335}]}")]
    [InlineData("{\"customerId\":\"c\",\"lines\":[{\"productId\":\"a\",\"quantity\":1,\"unitPrice\":79228162514264337593543950335},{\"productId\":\"b\",\"quantity\":1,\"unitPrice\":1}]}")]
    public async Task Place_InvalidLines_ReturnsBadRequestWithoutStoringOrder(string json)
    {
        // Arrange
        using var factory = new WebApplicationFactory<OrdersController>();
        using var client = factory.CreateClient();
        using var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

        // Act
        var response = await client.PostAsync("/orders", content, CancellationToken.None);
        var orders = await client.GetFromJsonAsync<object[]>("/orders", CancellationToken.None);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.NotNull(orders);
        Assert.Empty(orders);
    }

    [Fact]
    public async Task Place_ValidLines_CreatesReadableOrder()
    {
        // Arrange
        using var factory = new WebApplicationFactory<OrdersController>();
        using var client = factory.CreateClient();
        using var content = new StringContent(
            "{\"customerId\":\"c\",\"lines\":[{\"productId\":\"a\",\"quantity\":2,\"unitPrice\":5}]}",
            System.Text.Encoding.UTF8, "application/json");

        // Act
        var response = await client.PostAsync("/orders", content, CancellationToken.None);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
        var getResponse = await client.GetAsync(response.Headers.Location, CancellationToken.None);
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
    }

    [Fact]
    public async Task Place_MaximumRepresentableTotal_CreatesOrder()
    {
        // Arrange
        using var factory = new WebApplicationFactory<OrdersController>();
        using var client = factory.CreateClient();
        using var content = new StringContent(
            "{\"customerId\":\"c\",\"lines\":[{\"productId\":\"a\",\"quantity\":1,\"unitPrice\":79228162514264337593543950335}]}",
            System.Text.Encoding.UTF8, "application/json");

        // Act
        var response = await client.PostAsync("/orders", content, CancellationToken.None);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }
}
