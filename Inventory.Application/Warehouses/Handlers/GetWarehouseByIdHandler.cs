using Inventory.Application.Common.Exceptions;
using Inventory.Application.Common.Interfaces;
using Inventory.Application.Warehouses.DTO;
using Inventory.Application.Warehouses.Queries;
using MediatR;

namespace Inventory.Application.Warehouses.Handlers;


public class GetWarehouseByIdHandler : IRequestHandler<GetWarehouseByIdQuery, WarehouseResponse>

{
    private readonly IWarehouseRepository _warehouses;

    public GetWarehouseByIdHandler(IWarehouseRepository warehouses)
    {
        _warehouses = warehouses;
    }

    public async Task<WarehouseResponse> Handle(GetWarehouseByIdQuery query, CancellationToken ct)
    {
        var warehouse = await _warehouses.GetByIdReadOnlyAsync(query.Id, ct);
        if (warehouse is null)
            throw NotFoundException.For("Warehouse", query.Id);
        return new WarehouseResponse
        {
            Id = warehouse.Id,
            Code = warehouse.Code.Value,
            Name = warehouse.Name,
            IsActive = warehouse.IsActive
        };
    }
}