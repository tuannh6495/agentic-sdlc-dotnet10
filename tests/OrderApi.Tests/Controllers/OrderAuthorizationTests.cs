using System.Net;
using System.Net.Http.Json;
using OrderApi.Contracts;

namespace OrderApi.Tests.Controllers;

public class OrderAuthorizationTests
{
    [Fact]
    public void MissingOidcConfiguration_FailsAtStartup()
    {
        // Arrange
        using var factory = new OrderApiTestFactory(provideAuthenticationConfiguration: false);

        // Act
        var exception = Assert.ThrowsAny<Exception>(() => factory.CreateClient());

        // Assert
        Assert.Contains("Authentication:Authority", exception.ToString(), StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("GET", "/orders")]
    [InlineData("GET", "/orders/00000000-0000-0000-0000-000000000001")]
    [InlineData("POST", "/orders")]
    [InlineData("POST", "/orders/00000000-0000-0000-0000-000000000001/cancel")]
    public async Task Orders_Anonymous_ReturnsUnauthorized(string method, string path)
    {
        // Arrange
        using var factory = new OrderApiTestFactory();
        using var client = factory.CreateClient();
        using var request = new HttpRequestMessage(new HttpMethod(method), path);
        if (method == "POST" && path == "/orders")
        {
            request.Content = JsonContent.Create(
                new { lines = new[] { new OrderLineRequest("sku", 1, 5m) } });
        }

        // Act
        var response = await client.SendAsync(request, CancellationToken.None);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData(" ")]
    [InlineData("alice|bob")]
    public async Task Orders_AuthenticatedSubjectWithoutSingleNonEmptySub_ReturnsForbidden(string subject)
    {
        // Arrange
        using var factory = new OrderApiTestFactory();
        using var client = factory.CreateAuthenticatedClient(subject);

        // Act
        var response = await client.GetAsync("/orders", CancellationToken.None);

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task JwtBearer_ValidToken_CreatesOrderForSubject()
    {
        // Arrange
        using var factory = new OrderApiTestFactory(useJwtBearer: true);
        using var client = factory.CreateBearerClient("alice");

        // Act
        var response = await client.PostAsJsonAsync("/orders",
            new { customerId = "bob", lines = new[] { new OrderLineRequest("sku", 1, 5m) } }, CancellationToken.None);
        var order = await response.Content.ReadFromJsonAsync<OrderResponse>(CancellationToken.None);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(order);
        Assert.Equal("alice", order.CustomerId);
    }

    [Theory]
    [InlineData("https://untrusted.example", "orders")]
    [InlineData("https://issuer.example", "other-audience")]
    public async Task JwtBearer_InvalidIssuerOrAudience_ReturnsUnauthorized(string issuer, string audience)
    {
        // Arrange
        using var factory = new OrderApiTestFactory(useJwtBearer: true);
        using var client = factory.CreateBearerClient("alice", issuer, audience);

        // Act
        var response = await client.GetAsync("/orders", CancellationToken.None);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task JwtBearer_ExpiredToken_ReturnsUnauthorized()
    {
        // Arrange
        using var factory = new OrderApiTestFactory(useJwtBearer: true);
        using var client = factory.CreateBearerClient("alice", expires: DateTime.UtcNow.AddMinutes(-10));

        // Act
        var response = await client.GetAsync("/orders", CancellationToken.None);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task JwtBearer_InvalidSignature_ReturnsUnauthorized()
    {
        // Arrange
        using var factory = new OrderApiTestFactory(useJwtBearer: true);
        using var client = factory.CreateBearerClient("alice", useTrustedSigningKey: false);

        // Act
        var response = await client.GetAsync("/orders", CancellationToken.None);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Orders_DifferentSubject_CannotReadOrCancel()
    {
        // Arrange
        using var factory = new OrderApiTestFactory();
        using var alice = factory.CreateAuthenticatedClient("alice");
        using var bob = factory.CreateAuthenticatedClient("bob");
        var created = await alice.PostAsJsonAsync("/orders",
            new { customerId = "bob", lines = new[] { new OrderLineRequest("sku", 1, 5m) } }, CancellationToken.None);
        var order = await created.Content.ReadFromJsonAsync<OrderResponse>(CancellationToken.None);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.NotNull(order);

        // Act
        var read = await bob.GetAsync($"/orders/{order.Id}", CancellationToken.None);
        var cancel = await bob.PostAsync($"/orders/{order.Id}/cancel", null, CancellationToken.None);
        var list = await bob.GetFromJsonAsync<OrderResponse[]>("/orders", CancellationToken.None);
        var spoofedFilter = await bob.GetFromJsonAsync<OrderResponse[]>("/orders?customerId=alice", CancellationToken.None);
        var own = await alice.GetFromJsonAsync<OrderResponse>($"/orders/{order.Id}", CancellationToken.None);

        // Assert
        Assert.Equal("alice", order.CustomerId);
        Assert.Equal(HttpStatusCode.NotFound, read.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, cancel.StatusCode);
        Assert.NotNull(list);
        Assert.Empty(list);
        Assert.NotNull(spoofedFilter);
        Assert.Empty(spoofedFilter);
        Assert.NotNull(own);
        Assert.Equal("Pending", own.Status);
    }
}
