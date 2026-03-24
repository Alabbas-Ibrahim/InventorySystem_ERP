using FluentValidation;
using Inventory.Application.Warehouses.Queries;

namespace Inventory.Application.Warehouses.Validators;

public sealed class SearchWarehouseValidator : AbstractValidator<SearchWarehouseQuery>
{
    private const int MaxPageSize = 100;
    
    public SearchWarehouseValidator()
    {
        RuleFor(x => x.Request.PageNumber)
            .GreaterThanOrEqualTo(1);

        RuleFor(x => x.Request.PageSize)
            .InclusiveBetween(1, MaxPageSize);
    }
}