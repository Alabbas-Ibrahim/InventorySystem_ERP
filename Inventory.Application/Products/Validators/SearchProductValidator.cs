using FluentValidation;
using Inventory.Application.Products.Queries;

namespace Inventory.Application.Products.Validators;

public sealed class SearchProductValidator : AbstractValidator<SearchProductsQuery>
{
    private const int MaxPageSize = 100;

    public SearchProductValidator()
    {
        RuleFor(x => x.Request.PageNumber)
            .GreaterThanOrEqualTo(1);

        RuleFor(x => x.Request.PageSize)
            .InclusiveBetween(1, MaxPageSize);
    }
}