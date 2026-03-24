using FluentValidation.Validators;
using FluentValidation;
using Inventory.Application.Warehouses.Commands;

namespace Inventory.Application.Warehouses.Validators;

public sealed class CreateWarehouseValidator : AbstractValidator<CreateWarehouseCommand>
{
    public CreateWarehouseValidator()
    {
        RuleFor(x => x.Request.Name)
            .NotEmpty()
            .MaximumLength(100);
    }
}