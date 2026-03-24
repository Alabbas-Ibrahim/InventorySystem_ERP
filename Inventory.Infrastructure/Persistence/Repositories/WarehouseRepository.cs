using Inventory.Application.Common.Interfaces;
using Inventory.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Infrastructure.Persistence.Repositories;

public sealed class WarehouseRepository : IWarehouseRepository
{
    private readonly AppDbContext _context;

    public WarehouseRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Warehouse warehouse, CancellationToken ct)
        => await _context.Warehouses.AddAsync(warehouse, ct);

    public async Task<Warehouse?> GetByIdAsync(int id, CancellationToken ct)
        => await _context.Warehouses.FirstOrDefaultAsync(w => w.Id == id, ct);

    public async Task<Warehouse?> GetByIdReadOnlyAsync(int id, CancellationToken ct)
        => await _context.Warehouses.AsNoTracking().FirstOrDefaultAsync(w => w.Id == id, ct);

    public IQueryable<Warehouse> QueryReadOnly()
        => _context.Warehouses.AsNoTracking();
}