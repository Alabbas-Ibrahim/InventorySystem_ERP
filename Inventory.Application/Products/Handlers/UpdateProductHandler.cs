using Inventory.Application.Common.Exceptions;
using Inventory.Application.Common.Interfaces;
using Inventory.Application.Products.Commands;
using Inventory.Application.Products.DTO;
using MediatR;

namespace Inventory.Application.Products.Handlers;

public sealed class UpdateProductHandler : IRequestHandler<UpdateProductCommand, ProductResponse>
{
    private readonly IProductRepository _productRepo;
    private readonly IUnitOfWork _uow;

    public UpdateProductHandler(IProductRepository productRepo, IUnitOfWork uow)
    {
        _productRepo = productRepo;
        _uow = uow;
    }
    
    public async Task<ProductResponse> Handle(UpdateProductCommand command, CancellationToken cancellationToken)
    {
        var req = command.Request;
        
        var product = await _productRepo.GetByIdAsync(command.Id);
        if (product is null)
        {
            throw new NotFoundException("Product Not found.");
        }

        var finalName = req.Name ?? product.Name;
        var finalUnit = req.Unit ?? product.Unit;
        var finalCategoryId = req.CategoryId ?? product.CategoryId;
        
        product.UpdateDetails(finalName,finalUnit,finalCategoryId);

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