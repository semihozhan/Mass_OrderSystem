using FluentValidation;

namespace OrderService.Application.Orders.CreateOrder;

public sealed class CreateOrderCommandValidator
    : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderCommandValidator()
    {
        RuleFor(command => command.CustomerId)
            .NotEmpty();

        RuleFor(command => command.Currency)
            .NotEmpty()
            .Length(3)
            .Matches("^[A-Za-z]{3}$")
            .WithMessage(
                "Currency must be a three-letter ISO-style currency code.");

        RuleFor(command => command.Items)
            .NotNull()
            .NotEmpty()
            .WithMessage(
                "At least one order item is required.");

        RuleForEach(command => command.Items)
            .SetValidator(new CreateOrderItemCommandValidator());

        RuleFor(command => command.Items)
            .Must(HaveUniqueProducts)
            .When(command => command.Items is not null)
            .WithMessage(
                "The same product cannot be added more than once.");
    }

    private static bool HaveUniqueProducts(
        IReadOnlyCollection<CreateOrderItemCommand> items)
    {
        return items
            .Select(item => item.ProductId)
            .Distinct()
            .Count() == items.Count;
    }
}

internal sealed class CreateOrderItemCommandValidator
    : AbstractValidator<CreateOrderItemCommand>
{
    public CreateOrderItemCommandValidator()
    {
        RuleFor(item => item.ProductId)
            .NotEmpty();

        RuleFor(item => item.ProductName)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(item => item.UnitPrice)
            .GreaterThan(0);

        RuleFor(item => item.Quantity)
            .GreaterThan(0)
            .LessThanOrEqualTo(1000);
    }
}