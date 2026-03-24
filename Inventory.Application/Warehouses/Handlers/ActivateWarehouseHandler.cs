using Inventory.Application.Common.Exceptions;
using Inventory.Application.Common.Interfaces;
using Inventory.Application.Warehouses.Commands;
using Inventory.Application.Warehouses.DTO;
using MediatR;

namespace Inventory.Application.Warehouses.Handlers;

public sealed class ActivateWarehouseHandler
    : IRequestHandler<ActivateWarehouseCommand, WarehouseResponse>
{
    private readonly IWarehouseRepository _warehouses;
    private readonly IUnitOfWork _uow;

    public ActivateWarehouseHandler(IWarehouseRepository warehouses, IUnitOfWork uow)
    {
        _warehouses = warehouses;
        _uow = uow;
    }

    public async Task<WarehouseResponse> Handle(ActivateWarehouseCommand command, CancellationToken ct)
    {
        var w = await _warehouses.GetByIdAsync(command.Id, ct);
        if (w is null)
            throw NotFoundException.For("Warehouse", command.Id);

        if (w.IsActive)
        {
            return new WarehouseResponse
            {
                Id = w.Id,
                Code = w.Code.Value,
                Name = w.Name,
                IsActive = w.IsActive
            };
        }

        w.Activate();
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