using Domain.ValueObjects;
using FluentAssertions;
using Xunit;

namespace WebApi.Tests.Domain;

/// <summary>
/// Unit tests for Money value object.
/// </summary>
public class MoneyTests
{
    [Fact]
    public void Create_WithValidAmount_ReturnsMoney()
    {
        // Act
        var result = Money.Create(100.00m, Currency.USD);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Amount.Should().Be(100.00m);
        result.Value.Currency.Should().Be(Currency.USD);
    }

    [Fact]
    public void Create_WithNegativeAmount_ReturnsFailure()
    {
        // Act
        var result = Money.Create(-10.00m, Currency.USD);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(MoneyErrors.NegativeAmount);
    }

    [Fact]
    public void Create_RoundsToTwoDecimals()
    {
        // Act
        var result = Money.Create(10.999m, Currency.USD);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Amount.Should().Be(11.00m);
    }

    [Fact]
    public void Add_WithSameCurrency_ReturnsSum()
    {
        // Arrange
        var money1 = Money.Create(10.00m, Currency.USD).Value;
        var money2 = Money.Create(20.00m, Currency.USD).Value;

        // Act
        var result = money1 + money2;

        // Assert
        result.Amount.Should().Be(30.00m);
        result.Currency.Should().Be(Currency.USD);
    }

    [Fact]
    public void Add_WithDifferentCurrency_ThrowsException()
    {
        // Arrange
        var money1 = Money.Create(10.00m, Currency.USD).Value;
        var money2 = Money.Create(20.00m, Currency.EUR).Value;

        // Act
        var act = () => money1 + money2;

        // Assert
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*different currencies*");
    }

    [Fact]
    public void Multiply_ReturnsProduct()
    {
        // Arrange
        var money = Money.Create(10.00m, Currency.USD).Value;

        // Act
        var result = money * 3;

        // Assert
        result.Amount.Should().Be(30.00m);
    }

    [Fact]
    public void Zero_ReturnsZeroAmount()
    {
        // Act
        var result = Money.Zero(Currency.EUR);

        // Assert
        result.Amount.Should().Be(0);
        result.Currency.Should().Be(Currency.EUR);
    }
}
