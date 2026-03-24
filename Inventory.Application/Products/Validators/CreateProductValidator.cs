using Inventory.Application.Products.Commands;
using FluentValidation;
namespace Inventory.Application.Products.Validators;

public sealed class CreateProductValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductValidator()
    {
        RuleFor(c => c.Request.Sku)
            .NotEmpty().MaximumLength(20);
        
        RuleFor(c => c.Request.Name)
            .NotEmpty().MaximumLength(100);

        RuleFor(c => c.Request.Unit)
            .NotEmpty().MaximumLength(20);
    }
}