using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using OrderApi.Contracts;

namespace OrderApi.Tests.Controllers;

public class OrdersHttpTests
{
    [Fact]
    public async Task List_StatusAndCustomer_ReturnsOnlyMatchingOrders()
    {
        // Arrange
        using var factory = new OrderApiTestFactory();
        using var client = factory.CreateAuthenticatedClient("customer-1");
        using var otherCustomer = factory.CreateAuthenticatedClient("customer-2");
        var first = await client.PostAsJsonAsync("/orders", new PlaceOrderRequest([new OrderLineRequest("sku", 1, 5m)]), CancellationToken.None);
        var second = await client.PostAsJsonAsync("/orders", new PlaceOrderRequest([new OrderLineRequest("sku", 1, 5m)]), CancellationToken.None);
        var third = await otherCustomer.PostAsJsonAsync("/orders", new PlaceOrderRequest([new OrderLineRequest("sku", 1, 5m)]), CancellationToken.None);
        var firstOrder = await first.Content.ReadFromJsonAsync<OrderResponse>(CancellationToken.None);
        var thirdOrder = await third.Content.ReadFromJsonAsync<OrderResponse>(CancellationToken.None);
        Assert.NotNull(firstOrder);
        Assert.NotNull(thirdOrder);
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await client.PostAsync($"/orders/{firstOrder.Id}/cancel", null, CancellationToken.None)).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await otherCustomer.PostAsync($"/orders/{thirdOrder.Id}/cancel", null, CancellationToken.None)).StatusCode);

        // Act
        var cancelled = await client.GetFromJsonAsync<OrderResponse[]>("/orders?customerId=customer-1&status=Cancelled", CancellationToken.None);
        var pending = await client.GetFromJsonAsync<OrderResponse[]>("/orders?status=Pending", CancellationToken.None);
        var all = await client.GetFromJsonAsync<OrderResponse[]>("/orders", CancellationToken.None);
        var none = await client.GetFromJsonAsync<OrderResponse[]>("/orders?customerId=missing&status=Pending", CancellationToken.None);

        // Assert
        Assert.NotNull(cancelled);
        Assert.Equal(firstOrder.Id, Assert.Single(cancelled).Id);
        Assert.NotNull(pending);
        Assert.Equal("Pending", Assert.Single(pending).Status);
        Assert.NotNull(all);
        Assert.Equal(2, all.Length);
        Assert.NotNull(none);
        Assert.Empty(none);
    }

    [Theory]
    [InlineData("")]
    [InlineData("%20%20")]
    [InlineData("unknown")]
    [InlineData("pending")]
    [InlineData("1")]
    [InlineData("Pending,Cancelled")]
    public async Task List_InvalidStatus_ReturnsBadRequest(string status)
    {
        // Arrange
        using var factory = new OrderApiTestFactory();
        using var client = factory.CreateAuthenticatedClient("c");

        // Act
        var response = await client.GetAsync($"/orders?status={status}", CancellationToken.None);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task List_CustomerIdProvided_ReturnsOnlyExactMatches()
    {
        // Arrange
        using var factory = new OrderApiTestFactory();
        using var client = factory.CreateAuthenticatedClient("customer-1");
        using var mixedCase = factory.CreateAuthenticatedClient("Customer-1");
        using var otherCustomer = factory.CreateAuthenticatedClient("customer-2");
        Assert.Equal(HttpStatusCode.Created, (await client.PostAsJsonAsync("/orders", new PlaceOrderRequest([new OrderLineRequest("sku", 1, 5m)]), CancellationToken.None)).StatusCode);
        Assert.Equal(HttpStatusCode.Created, (await mixedCase.PostAsJsonAsync("/orders", new PlaceOrderRequest([new OrderLineRequest("sku", 1, 5m)]), CancellationToken.None)).StatusCode);
        Assert.Equal(HttpStatusCode.Created, (await otherCustomer.PostAsJsonAsync("/orders", new PlaceOrderRequest([new OrderLineRequest("sku", 1, 5m)]), CancellationToken.None)).StatusCode);
        Assert.Equal(HttpStatusCode.Created, (await client.PostAsJsonAsync("/orders", new PlaceOrderRequest([new OrderLineRequest("sku", 1, 5m)]), CancellationToken.None)).StatusCode);

        // Act
        var matches = await client.GetFromJsonAsync<OrderResponse[]>("/orders?customerId=customer-1", CancellationToken.None);
        var all = await client.GetFromJsonAsync<OrderResponse[]>("/orders", CancellationToken.None);
        var none = await client.GetFromJsonAsync<OrderResponse[]>("/orders?customerId=missing", CancellationToken.None);

        // Assert
        Assert.NotNull(matches);
        Assert.Equal(2, matches.Length);
        Assert.All(matches, order => Assert.Equal("customer-1", order.CustomerId));
        Assert.NotNull(all);
        Assert.Equal(2, all.Length);
        Assert.NotNull(none);
        Assert.Empty(none);
    }

    [Theory]
    [InlineData("/orders?customerId=")]
    [InlineData("/orders?customerId=%20%20")]
    public async Task List_EmptyCustomerId_ReturnsBadRequest(string url)
    {
        // Arrange
        using var factory = new OrderApiTestFactory();
        using var client = factory.CreateAuthenticatedClient("c");

        // Act
        var response = await client.GetAsync(url, CancellationToken.None);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task List_OpenApiDocument_DescribesFilterAndBadRequest()
    {
        // Arrange
        using var factory = new OrderApiTestFactory();
        using var client = factory.CreateClient();

        // Act
        using var document = await client.GetFromJsonAsync<JsonDocument>("/openapi/v1.json", CancellationToken.None);

        // Assert
        Assert.NotNull(document);
        var operation = document.RootElement.GetProperty("paths").GetProperty("/orders").GetProperty("get");
        var parameter = Assert.Single(operation.GetProperty("parameters").EnumerateArray(),
            item => item.GetProperty("name").GetString() == "customerId");
        Assert.Equal("query", parameter.GetProperty("in").GetString());
        Assert.False(parameter.TryGetProperty("required", out var required) && required.GetBoolean());
        var status = Assert.Single(operation.GetProperty("parameters").EnumerateArray(),
            item => item.GetProperty("name").GetString() == "status");
        Assert.Equal("query", status.GetProperty("in").GetString());
        Assert.False(status.TryGetProperty("required", out var statusRequired) && statusRequired.GetBoolean());
        Assert.True(operation.GetProperty("responses").TryGetProperty("400", out _));
        Assert.True(operation.GetProperty("responses").TryGetProperty("401", out _));
        Assert.True(operation.GetProperty("responses").TryGetProperty("403", out _));

        var place = document.RootElement.GetProperty("paths").GetProperty("/orders").GetProperty("post");
        Assert.True(place.GetProperty("responses").TryGetProperty("401", out _));
        Assert.True(place.GetProperty("responses").TryGetProperty("403", out _));
        var requestSchema = place.GetProperty("requestBody").GetProperty("content")
            .GetProperty("application/json").GetProperty("schema");
        var schemas = document.RootElement.GetProperty("components").GetProperty("schemas");
        var requestType = requestSchema.GetProperty("$ref").GetString()!.Split('/').Last();
        var requestProperties = schemas.GetProperty(requestType).GetProperty("properties");
        Assert.True(requestProperties.TryGetProperty("lines", out _));
        Assert.False(requestProperties.TryGetProperty("customerId", out _));
    }

    [Theory]
    [InlineData("{\"lines\":null}")]
    [InlineData("{\"lines\":[]}")]
    [InlineData("{\"lines\":[null]}")]
    [InlineData("{\"lines\":[{\"productId\":\"a\",\"quantity\":0,\"unitPrice\":5}]}")]
    [InlineData("{\"lines\":[{\"productId\":\"a\",\"quantity\":1,\"unitPrice\":-1}]}")]
    [InlineData("{\"lines\":[{\"productId\":\"a\",\"quantity\":2,\"unitPrice\":79228162514264337593543950335}]}")]
    [InlineData("{\"lines\":[{\"productId\":\"a\",\"quantity\":1,\"unitPrice\":79228162514264337593543950335},{\"productId\":\"b\",\"quantity\":1,\"unitPrice\":1}]}")]
    public async Task Place_InvalidLines_ReturnsBadRequestWithoutStoringOrder(string json)
    {
        // Arrange
        using var factory = new OrderApiTestFactory();
        using var client = factory.CreateAuthenticatedClient("c");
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
        using var factory = new OrderApiTestFactory();
        using var client = factory.CreateAuthenticatedClient("c");
        using var content = new StringContent(
            "{\"lines\":[{\"productId\":\"a\",\"quantity\":2,\"unitPrice\":5}]}",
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
        using var factory = new OrderApiTestFactory();
        using var client = factory.CreateAuthenticatedClient("c");
        using var content = new StringContent(
            "{\"lines\":[{\"productId\":\"a\",\"quantity\":1,\"unitPrice\":79228162514264337593543950335}]}",
            System.Text.Encoding.UTF8, "application/json");

        // Act
        var response = await client.PostAsync("/orders", content, CancellationToken.None);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task List_CustomerIdDifferentCase_ReturnsEmptyList()
    {
        // Arrange
        using var factory = new OrderApiTestFactory();
        using var client = factory.CreateAuthenticatedClient("customer-1");
        var createResponse = await client.PostAsJsonAsync(
            "/orders",
            new PlaceOrderRequest([new OrderLineRequest("sku", 1, 5m)]),
            CancellationToken.None);
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        // Act
        var response = await client.GetAsync("/orders?customerId=Customer-1", CancellationToken.None);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var orders = await response.Content.ReadFromJsonAsync<OrderResponse[]>(CancellationToken.None);
        Assert.NotNull(orders);
        Assert.Empty(orders);
    }

    [Fact]
    public async Task List_StatusWithoutMatches_ReturnsEmptyList()
    {
        // Arrange
        using var factory = new OrderApiTestFactory();
        using var client = factory.CreateAuthenticatedClient("customer-1");
        var createResponse = await client.PostAsJsonAsync(
            "/orders",
            new PlaceOrderRequest([new OrderLineRequest("sku", 1, 5m)]),
            CancellationToken.None);
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        // Act
        var response = await client.GetAsync("/orders?status=Cancelled", CancellationToken.None);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var orders = await response.Content.ReadFromJsonAsync<OrderResponse[]>(CancellationToken.None);
        Assert.NotNull(orders);
        Assert.Empty(orders);
    }
}
