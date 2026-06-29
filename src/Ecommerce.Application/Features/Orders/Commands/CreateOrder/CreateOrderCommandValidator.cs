using FluentValidation;

namespace Ecommerce.Application.Features.Orders.Commands.CreateOrder;

public class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderCommandValidator()
    {
        RuleFor(command => command.CustomerId)
            .NotEmpty().WithMessage("CustomerId is required.");

        RuleFor(command => command.Items)
            .NotEmpty().WithMessage("The order must contain at least one item.");

        RuleForEach(command => command.Items).ChildRules(itemRules =>
        {
            itemRules.RuleFor(orderItem => orderItem.ProductName)
                .NotEmpty().WithMessage("Product name is required.")
                .MaximumLength(200).WithMessage("Product name must be at most 200 characters.");

            itemRules.RuleFor(orderItem => orderItem.Quantity)
                .GreaterThan(0).WithMessage("Quantity must be greater than zero.");

            itemRules.RuleFor(orderItem => orderItem.UnitPrice)
                .GreaterThan(0).WithMessage("Unit price must be greater than zero.");
        });
    }
}
