using Inventory.Application.Warehouses.DTO;
using MediatR;

namespace Inventory.Application.Warehouses.Queries;

public sealed record GetWarehouseByIdQuery(int Id)
: IRequest<WarehouseResponse>;