using Domain.Common;

namespace Domain.ValueObjects;

/// <summary>
/// Value object representing monetary values.
/// Immutable and validated upon creation.
/// </summary>
public sealed record Money
{
    public decimal Amount { get; }
    public Currency Currency { get; }

    private Money(decimal amount, Currency currency)
    {
        Amount = amount;
        Currency = currency;
    }

    public static Result<Money> Create(decimal amount, Currency currency)
    {
        if (amount < 0)
            return Result.Failure<Money>(MoneyErrors.NegativeAmount);

        return Result.Success(new Money(Math.Round(amount, 2), currency));
    }

    public static Money Zero(Currency currency) => new(0, currency);

    public Money Add(Money other)
    {
        if (Currency != other.Currency)
            throw new InvalidOperationException("Cannot add different currencies");

        return new Money(Amount + other.Amount, Currency);
    }

    public Money Subtract(Money other)
    {
        if (Currency != other.Currency)
            throw new InvalidOperationException("Cannot subtract different currencies");

        return new Money(Amount - other.Amount, Currency);
    }

    public Money Multiply(int quantity)
        => new(Amount * quantity, Currency);

    public static Money operator +(Money left, Money right) => left.Add(right);
    public static Money operator -(Money left, Money right) => left.Subtract(right);
    public static Money operator *(Money money, int quantity) => money.Multiply(quantity);
}

public enum Currency
{
    USD,
    EUR,
    JPY,
    VND
}

public static class MoneyErrors
{
    public static readonly Error NegativeAmount = new(
        "Money.NegativeAmount",
        "Amount cannot be negative");
}
