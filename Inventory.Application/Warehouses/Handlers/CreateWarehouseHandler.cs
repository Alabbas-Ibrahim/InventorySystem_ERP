using Inventory.Application.Common.Interfaces;
using Inventory.Application.Warehouses.Commands;
using Inventory.Application.Warehouses.DTO;
using Inventory.Domain.Entities;
using Inventory.Domain.ValueObjects;
using MediatR;

namespace Inventory.Application.Warehouses.Handlers;

public sealed class CreateWarehouseHandler : IRequestHandler<CreateWarehouseCommand,WarehouseResponse>
{
    private readonly IWarehouseRepository _warehouses;
    private readonly IWarehouseCodeGenerator _codeGen;
    private readonly IUnitOfWork _uow;

    public CreateWarehouseHandler(IWarehouseRepository warehouses, IWarehouseCodeGenerator codeGen, IUnitOfWork uow)
    {
        _warehouses = warehouses;
        _codeGen = codeGen;
        _uow = uow;
    }

    public async Task<WarehouseResponse> Handle(CreateWarehouseCommand command, CancellationToken cancellationToken)
    {
        var name = command.Request.Name;

        var CodeString = await _codeGen.NextAsync(cancellationToken);
        var code = WarehouseCode.Create(CodeString);

        var warehouse = Warehouse.Create(code, name);

        await _warehouses.AddAsync(warehouse, cancellationToken);
        await _uow.SaveChangesAsync();
        
        return new WarehouseResponse
        {
            Id = warehouse.Id,
            Code = warehouse.Code.Value,
            Name = warehouse.Name,
            IsActive = warehouse.IsActive
        };
    }
}