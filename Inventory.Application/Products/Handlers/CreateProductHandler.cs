using Inventory.Application.Common.Interfaces;
using Inventory.Application.Products.Commands;
using Inventory.Application.Products.DTO;
using Inventory.Domain.Entities;
using Inventory.Domain.ValueObjects;
using MediatR;

namespace Inventory.Application.Products.Handlers;

public sealed class CreateProductHandler : IRequestHandler<CreateProductCommand, ProductResponse>
{
    private readonly IProductRepository _products;
    private readonly IUnitOfWork _uow;

    public CreateProductHandler(IProductRepository products, IUnitOfWork uow)
    {
        _products = products;
        _uow = uow;
    }

    public async Task<ProductResponse> Handle(CreateProductCommand command, CancellationToken cancellationToken)
    {
        var req = command.Request;

        var exisiting = await _products.GetBySkuAsync(req.Sku);
        if (exisiting is not null)
            throw new Exception("Sku is already existing");

        var product = Product.Create(
            Sku.Create(req.Sku),
            req.Name,
            req.Unit,
            req.CategoryId
        );

        return new ProductResponse
        {
            Id = product.Id,
            Sku = product.Sku.Value,
            Name = product.Name,
            Unit = product.Unit,
            IsActive = product.IsActive,
            CategoryId = product.CategoryId
        };
    }
}