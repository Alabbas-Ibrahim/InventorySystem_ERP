using Inventory.Application.Warehouses.DTO;
using MediatR;

namespace Inventory.Application.Warehouses.Commands;

public sealed record DeactiveWarehuseCommand(int Id)
    : IRequest<WarehouseResponse>; 