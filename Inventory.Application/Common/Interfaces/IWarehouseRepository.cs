using Inventory.Domain.Entities;

namespace Inventory.Application.Common.Interfaces;

public interface IWarehouseRepository
{
    Task AddAsync(Warehouse warehouses, CancellationToken ct);
    Task<Warehouse?> GetByIdAsync(int id, CancellationToken ct);              
    Task<Warehouse?> GetByIdReadOnlyAsync(int id, CancellationToken ct);      
    IQueryable<Warehouse> QueryReadOnly();                               
}