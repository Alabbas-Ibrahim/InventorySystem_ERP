using Inventory.Application.Common.Models;
using Inventory.Application.Warehouses.DTO;
using MediatR;

namespace Inventory.Application.Warehouses.Queries;

public sealed record SearchWarehouseQuery(SearchWarehouseRequest Request)
    : IRequest<PageResult<WarehouseResponse>>;