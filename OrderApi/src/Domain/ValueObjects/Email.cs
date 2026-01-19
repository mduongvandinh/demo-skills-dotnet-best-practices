using System.Text.RegularExpressions;
using Domain.Common;

namespace Domain.ValueObjects;

/// <summary>
/// Value object representing a valid email address.
/// Validates format upon creation.
/// </summary>
public sealed partial record Email
{
    public string Value { get; }

    private Email(string value) => Value = value;

    public static Result<Email> Create(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return Result.Failure<Email>(EmailErrors.Empty);

        if (email.Length > 256)
            return Result.Failure<Email>(EmailErrors.TooLong);

        if (!EmailRegex().IsMatch(email))
            return Result.Failure<Email>(EmailErrors.InvalidFormat);

        return Result.Success(new Email(email.ToLowerInvariant()));
    }

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled)]
    private static partial Regex EmailRegex();

    public override string ToString() => Value;
}

public static class EmailErrors
{
    public static readonly Error Empty = new(
        "Email.Empty",
        "Email cannot be empty");

    public static readonly Error TooLong = new(
        "Email.TooLong",
        "Email cannot exceed 256 characters");

    public static readonly Error InvalidFormat = new(
        "Email.InvalidFormat",
        "Email format is invalid");
}
