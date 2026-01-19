using System.Net;
using System.Net.Http.Json;
using Application.Orders.Queries.GetOrder;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using WebApi.Controllers;
using Xunit;

namespace WebApi.Tests;

/// <summary>
/// Integration tests for Orders API.
/// Uses WebApplicationFactory for in-memory testing.
/// </summary>
public class OrdersApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public OrdersApiTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetOrders_ReturnsOk()
    {
        // Act
        var response = await _client.GetAsync("/api/v1/orders");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetOrder_WithNonExistentId_ReturnsNotFound()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();

        // Act
        var response = await _client.GetAsync($"/api/v1/orders/{nonExistentId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task CreateOrder_WithValidData_ReturnsCreated()
    {
        // Arrange
        var request = new CreateOrderRequest(
            CustomerId: Guid.NewGuid(),
            Items:
            [
                new CreateOrderItemRequest(
                    ProductId: Guid.NewGuid(),
                    ProductName: "Test Product",
                    Quantity: 2,
                    UnitPrice: 10.00m)
            ]);

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/orders", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        response.Headers.Location.Should().NotBeNull();

        var orderId = await response.Content.ReadFromJsonAsync<Guid>();
        orderId.Should().NotBeEmpty();
    }

    [Fact]
    public async Task CreateOrder_WithEmptyItems_ReturnsBadRequest()
    {
        // Arrange
        var request = new CreateOrderRequest(
            CustomerId: Guid.NewGuid(),
            Items: []);

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/orders", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreateOrder_WithInvalidQuantity_ReturnsBadRequest()
    {
        // Arrange
        var request = new CreateOrderRequest(
            CustomerId: Guid.NewGuid(),
            Items:
            [
                new CreateOrderItemRequest(
                    ProductId: Guid.NewGuid(),
                    ProductName: "Test Product",
                    Quantity: 0, // Invalid
                    UnitPrice: 10.00m)
            ]);

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/orders", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreateAndGetOrder_ReturnsCorrectData()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        var request = new CreateOrderRequest(
            CustomerId: customerId,
            Items:
            [
                new CreateOrderItemRequest(
                    ProductId: productId,
                    ProductName: "Test Product",
                    Quantity: 3,
                    UnitPrice: 15.00m)
            ],
            Notes: "Test order");

        // Act - Create
        var createResponse = await _client.PostAsJsonAsync("/api/v1/orders", request);
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var orderId = await createResponse.Content.ReadFromJsonAsync<Guid>();

        // Act - Get
        var getResponse = await _client.GetAsync($"/api/v1/orders/{orderId}");
        getResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var order = await getResponse.Content.ReadFromJsonAsync<OrderDto>();

        // Assert
        order.Should().NotBeNull();
        order!.Id.Should().Be(orderId);
        order.CustomerId.Should().Be(customerId);
        order.Status.Should().Be("Pending");
        order.TotalAmount.Should().Be(45.00m); // 3 * 15.00
        order.Items.Should().HaveCount(1);
        order.Items[0].ProductId.Should().Be(productId);
        order.Items[0].Quantity.Should().Be(3);
    }

    [Fact]
    public async Task CancelOrder_WithValidOrder_ReturnsNoContent()
    {
        // Arrange - Create order first
        var createRequest = new CreateOrderRequest(
            CustomerId: Guid.NewGuid(),
            Items:
            [
                new CreateOrderItemRequest(
                    ProductId: Guid.NewGuid(),
                    ProductName: "Test Product",
                    Quantity: 1,
                    UnitPrice: 10.00m)
            ]);

        var createResponse = await _client.PostAsJsonAsync("/api/v1/orders", createRequest);
        var orderId = await createResponse.Content.ReadFromJsonAsync<Guid>();

        // Act - Cancel
        var cancelRequest = new CancelOrderRequest("Customer changed mind");
        var cancelResponse = await _client.PostAsJsonAsync(
            $"/api/v1/orders/{orderId}/cancel",
            cancelRequest);

        // Assert
        cancelResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

        // Verify order is cancelled
        var getResponse = await _client.GetAsync($"/api/v1/orders/{orderId}");
        var order = await getResponse.Content.ReadFromJsonAsync<OrderDto>();
        order!.Status.Should().Be("Cancelled");
    }

    [Fact]
    public async Task HealthCheck_ReturnsHealthy()
    {
        // Act
        var response = await _client.GetAsync("/health");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
