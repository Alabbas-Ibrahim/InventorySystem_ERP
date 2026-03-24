using Inventory.Application.Common.Interfaces;
using Inventory.Application.Products.Commands;
using Inventory.Application.Products.DTO;
using MediatR;

namespace Inventory.Application.Products.Handlers;

public sealed class ReactivateProductHandler
    : IRequestHandler<ReactivateProductCommand, ProductResponse>
{
    private readonly IProductRepository _products;
    private readonly IUnitOfWork _uow;

    public ReactivateProductHandler(IProductRepository products, IUnitOfWork uow)
    {
        _products = products;
        _uow = uow;
    }

    public async Task<ProductResponse> Handle(
        ReactivateProductCommand command,
        CancellationToken cancellationToken)
    {
        var product = await _products.GetByIdAsync(command.Id);
        if (product is null)
            throw new Exception("Product not found.");

        if (product.IsActive)
        {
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

        product.Activate();

        await _uow.SaveChangesAsync();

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