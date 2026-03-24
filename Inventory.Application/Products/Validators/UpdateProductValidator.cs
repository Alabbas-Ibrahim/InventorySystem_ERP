using FluentValidation;
using Inventory.Application.Products.Commands;

namespace Inventory.Application.Products.Validators;

public sealed class UpdateProductValidator : AbstractValidator<UpdateProductCommand>
{
    public UpdateProductValidator()
    {
        RuleFor(c => c.Request.Name)
            .NotEmpty()
            .MaximumLength(100)
            .When(c => c.Request.Name is not null);

        RuleFor(c => c.Request.Unit)
            .NotEmpty()
            .MaximumLength(20)
            .When(c => c.Request.Unit is not null);
    }
}