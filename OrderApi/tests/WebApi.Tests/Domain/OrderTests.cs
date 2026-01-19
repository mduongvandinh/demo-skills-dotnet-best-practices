using Domain.Entities;
using Domain.Errors;
using Domain.ValueObjects;
using FluentAssertions;
using Xunit;

namespace WebApi.Tests.Domain;

/// <summary>
/// Unit tests for Order aggregate.
/// Tests business rules and domain logic.
/// </summary>
public class OrderTests
{
    public class CreateMethod
    {
        [Fact]
        public void WithValidCustomerId_CreatesOrder()
        {
            // Arrange
            var customerId = CustomerId.New();

            // Act
            var result = Order.Create(customerId);

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Value.Id.Should().NotBe(OrderId.Empty);
            result.Value.CustomerId.Should().Be(customerId);
            result.Value.Status.Should().Be(OrderStatus.Pending);
            result.Value.DomainEvents.Should().HaveCount(1);
        }

        [Fact]
        public void WithEmptyCustomerId_ReturnsFailure()
        {
            // Arrange
            var customerId = CustomerId.Empty;

            // Act
            var result = Order.Create(customerId);

            // Assert
            result.IsFailure.Should().BeTrue();
            result.Error.Should().Be(OrderErrors.InvalidCustomerId);
        }
    }

    public class AddItemMethod
    {
        [Fact]
        public void WithValidItem_AddsToOrder()
        {
            // Arrange
            var order = CreatePendingOrder();
            var productId = ProductId.New();
            var unitPrice = Money.Create(10.00m, Currency.USD).Value;

            // Act
            var result = order.AddItem(productId, "Test Product", 2, unitPrice);

            // Assert
            result.IsSuccess.Should().BeTrue();
            order.Items.Should().HaveCount(1);
            order.TotalAmount.Amount.Should().Be(20.00m);
        }

        [Fact]
        public void WithExistingProduct_IncreasesQuantity()
        {
            // Arrange
            var order = CreatePendingOrder();
            var productId = ProductId.New();
            var unitPrice = Money.Create(10.00m, Currency.USD).Value;

            order.AddItem(productId, "Test Product", 2, unitPrice);

            // Act
            var result = order.AddItem(productId, "Test Product", 3, unitPrice);

            // Assert
            result.IsSuccess.Should().BeTrue();
            order.Items.Should().HaveCount(1);
            order.Items.First().Quantity.Should().Be(5);
            order.TotalAmount.Amount.Should().Be(50.00m);
        }

        [Fact]
        public void WithZeroQuantity_ReturnsFailure()
        {
            // Arrange
            var order = CreatePendingOrder();
            var unitPrice = Money.Create(10.00m, Currency.USD).Value;

            // Act
            var result = order.AddItem(ProductId.New(), "Test", 0, unitPrice);

            // Assert
            result.IsFailure.Should().BeTrue();
            result.Error.Should().Be(OrderErrors.InvalidQuantity);
        }
    }

    public class CancelMethod
    {
        [Fact]
        public void WhenPending_CancelsSuccessfully()
        {
            // Arrange
            var order = CreatePendingOrder();

            // Act
            var result = order.Cancel("Customer request");

            // Assert
            result.IsSuccess.Should().BeTrue();
            order.Status.Should().Be(OrderStatus.Cancelled);
            order.Notes.Should().Be("Customer request");
        }

        [Fact]
        public void WhenAlreadyCancelled_ReturnsFailure()
        {
            // Arrange
            var order = CreatePendingOrder();
            order.Cancel("First cancellation");

            // Act
            var result = order.Cancel("Second cancellation");

            // Assert
            result.IsFailure.Should().BeTrue();
            result.Error.Should().Be(OrderErrors.OrderAlreadyCancelled);
        }

        [Fact]
        public void WhenShipped_ReturnsFailure()
        {
            // Arrange
            var order = CreateShippedOrder();

            // Act
            var result = order.Cancel("Customer request");

            // Assert
            result.IsFailure.Should().BeTrue();
            result.Error.Should().Be(OrderErrors.CannotCancelShippedOrder);
        }
    }

    public class ConfirmMethod
    {
        [Fact]
        public void WithItems_ConfirmsSuccessfully()
        {
            // Arrange
            var order = CreateOrderWithItems();

            // Act
            var result = order.Confirm();

            // Assert
            result.IsSuccess.Should().BeTrue();
            order.Status.Should().Be(OrderStatus.Confirmed);
        }

        [Fact]
        public void WithoutItems_ReturnsFailure()
        {
            // Arrange
            var order = CreatePendingOrder();

            // Act
            var result = order.Confirm();

            // Assert
            result.IsFailure.Should().BeTrue();
            result.Error.Should().Be(OrderErrors.CannotConfirmEmptyOrder);
        }
    }

    private static Order CreatePendingOrder()
    {
        return Order.Create(CustomerId.New()).Value;
    }

    private static Order CreateOrderWithItems()
    {
        var order = Order.Create(CustomerId.New()).Value;
        var unitPrice = Money.Create(10.00m, Currency.USD).Value;
        order.AddItem(ProductId.New(), "Test Product", 1, unitPrice);
        return order;
    }

    private static Order CreateShippedOrder()
    {
        var order = CreateOrderWithItems();
        order.Confirm();
        order.Ship();
        return order;
    }
}
