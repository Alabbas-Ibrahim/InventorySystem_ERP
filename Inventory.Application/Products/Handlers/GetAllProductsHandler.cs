using Inventory.Application.Common.Interfaces;
using Inventory.Application.Products.DTO;
using Inventory.Application.Products.Queries;
using MediatR;

namespace Inventory.Application.Products.Handlers;

public sealed class GetAllProductsHandler : IRequestHandler<GetAllProductsQuery, IEnumerable<ProductResponse>>
{
    private readonly IProductRepository _products;

    public GetAllProductsHandler(IProductRepository products)
    {
        _products = products;
    }

    public async Task<IEnumerable<ProductResponse>> Handle(GetAllProductsQuery query, CancellationToken cancellationToken)
    {
        var list = await _products.GetAllAsync();

        return list.Select(p => new ProductResponse
        {
            Id = p.Id,
            Sku = p.Sku.Value,
            Name = p.Name,
            Unit = p.Unit,
            CategoryId = p.CategoryId,
            IsActive = p.IsActive
        });
    }
}