using Inventory.Application.Common.Interfaces;
using Inventory.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Infrastructure.Persistence.Repositories;

public class InventoryRepository : IInventoryRepository
{
    private readonly AppDbContext _context;

    public InventoryRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<InventoryItem?> GetByProductAndWarehouseAsync(int productId, int warehouseId)
    {
        return await _context.InventoryItems
            .FirstOrDefaultAsync(ii => ii.ProductId == productId && ii.WarehouseId == warehouseId);
    }

    public Task<bool> WarehouseHasAnyStockAsync(int warehouseId, CancellationToken ct)
        => _context.InventoryItems
            .AsNoTracking()
            .AnyAsync(i => i.WarehouseId == warehouseId && i.OnHand.Value > 0, ct);
    
    public async Task AddAsync(InventoryItem item)
    {
        await _context.InventoryItems.AddAsync(item);
    }

    public Task UpdateAsync(InventoryItem item)
    {
        _context.InventoryItems.Update(item);
        return Task.CompletedTask;
    }

    public async Task<bool> ProductHasAnyStock(int productId)
    {
        return await _context.InventoryItems
            .AnyAsync(i => i.ProductId == productId && i.OnHand.Value > 0);
    }
}