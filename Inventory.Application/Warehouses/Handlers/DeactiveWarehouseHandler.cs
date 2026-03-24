using Inventory.Application.Common.Exceptions;
using Inventory.Application.Common.Interfaces;
using Inventory.Application.Warehouses.Commands;
using Inventory.Application.Warehouses.DTO;
using MediatR;

namespace Inventory.Application.Warehouses.Handlers;

public sealed class DeactivateWarehouseHandler
    : IRequestHandler<DeactiveWarehuseCommand, WarehouseResponse>
{
    private readonly IWarehouseRepository _warehouses;
    private readonly IInventoryRepository _inventory;
    private readonly IUnitOfWork _uow;

    public DeactivateWarehouseHandler(IWarehouseRepository warehouses, IUnitOfWork uow, IInventoryRepository inventory)
    {
        _warehouses = warehouses;
        _uow = uow;
        _inventory = inventory;
    }

    public async Task<WarehouseResponse> Handle(DeactiveWarehuseCommand command, CancellationToken ct)
    {
        var w = await _warehouses.GetByIdAsync(command.Id, ct);
        if (w is null)
            throw NotFoundException.For("Warehouse", command.Id);

        if (!w.IsActive)
        {
            return new WarehouseResponse
            {
                Id = w.Id,
                Code = w.Code.Value,
                Name = w.Name,
                IsActive = w.IsActive
            };
        }

        var hasStock = await _inventory.WarehouseHasAnyStockAsync(w.Id, ct);
        if (hasStock)
            throw new ValidationException("Warehouse",
                "Cannot deactivate warehouse while it still has stock.");
        
        w.Deactivate();
        await _uow.SaveChangesAsync();

        return new WarehouseResponse
        {
            Id = w.Id,
            Code = w.Code.Value,
            Name = w.Name,
            IsActive = w.IsActive
        };
    }
}