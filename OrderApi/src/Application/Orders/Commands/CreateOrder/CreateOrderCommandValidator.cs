using FluentValidation;

namespace Application.Orders.Commands.CreateOrder;

/// <summary>
/// Validator for CreateOrderCommand.
/// Validates all input before the command handler executes.
/// </summary>
public sealed class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderCommandValidator()
    {
        RuleFor(x => x.CustomerId)
            .NotEmpty()
            .WithMessage("Customer ID is required");

        RuleFor(x => x.Items)
            .NotEmpty()
            .WithMessage("At least one item is required")
            .Must(items => items.Count <= 100)
            .WithMessage("Maximum 100 items per order");

        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(x => x.ProductId)
                .NotEmpty()
                .WithMessage("Product ID is required");

            item.RuleFor(x => x.ProductName)
                .NotEmpty()
                .MaximumLength(200)
                .WithMessage("Product name must be between 1 and 200 characters");

            item.RuleFor(x => x.Quantity)
                .InclusiveBetween(1, 1000)
                .WithMessage("Quantity must be between 1 and 1000");

            item.RuleFor(x => x.UnitPrice)
                .GreaterThan(0)
                .WithMessage("Unit price must be greater than 0");
        });

        RuleFor(x => x.Notes)
            .MaximumLength(1000)
            .When(x => x.Notes is not null);
    }
}
