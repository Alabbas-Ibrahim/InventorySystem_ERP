using Inventory.Application.Warehouses.DTO;
using MediatR;

namespace Inventory.Application.Warehouses.Commands;

public sealed record CreateWarehouseCommand(CreateWarehouseRequest Request)
    : IRequest<WarehouseResponse>;