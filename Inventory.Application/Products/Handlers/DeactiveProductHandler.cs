using Inventory.Application.Common.Interfaces;
using Inventory.Application.Products.Commands;
using Inventory.Application.Products.DTO;
using MediatR;

namespace Inventory.Application.Products.Handlers;

public sealed class DeactiveProductHandler : IRequestHandler<DeactiveProductCommand,ProductResponse>
{
    private readonly IProductRepository _productRepo;
    private readonly IInventoryRepository _inventory;
    private readonly IUnitOfWork _uow;
    private readonly ICurrentUserService _currentUser;


    public DeactiveProductHandler(IProductRepository productRepo, IUnitOfWork uow, IInventoryRepository inventory, ICurrentUserService currentUser)
    {
        _productRepo = productRepo;
        _uow = uow;
        _inventory = inventory;
        _currentUser = currentUser;
    }

    public async Task<ProductResponse> Handle(DeactiveProductCommand command, CancellationToken cancellationToken)
    {
        var product = await _productRepo.GetByIdAsync(command.Id);

        if (product is null)
        {
            throw new Exception("Product not found.");
        }

        if (product.IsDeleted)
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

        product.Delete(_currentUser.UserName ?? "system");
        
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