using Inventory.Application.Common.Interfaces;
using Inventory.Application.Products.DTO;
using Inventory.Application.Products.Queries;
using MediatR;

namespace Inventory.Application.Products.Handlers;

public sealed class GetProductByIdHandler 
    : IRequestHandler<GetProductByIdQuery, ProductResponse>
{
    private readonly IProductRepository _products;

    public GetProductByIdHandler(IProductRepository products)
    {
        _products = products;
    }

    public async Task<ProductResponse> Handle(
        GetProductByIdQuery query,
        CancellationToken cancellationToken)
    {
        var product = await _products.GetByIdReadOnlyAsync(query.Id);

        if (product is null)
            throw new Exception("Product not found.");

        return new ProductResponse
        {
            Id = product.Id,
            Sku = product.Sku.Value,
            Name = product.Name,
            Unit = product.Unit,
            CategoryId = product.CategoryId,
            IsActive = product.IsActive
        };
    }
}
