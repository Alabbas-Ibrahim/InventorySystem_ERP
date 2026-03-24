using Inventory.Application.Common.Interfaces;
using Inventory.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Infrastructure.Persistence.Repositories;

public class MovementRepository : IMovementRepository
{
    private readonly AppDbContext _context;

    public MovementRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Movement movement)
    {
        await _context.Movements.AddAsync(movement);
    }

    public async Task<IEnumerable<Movement>> GetByProductIdAsync(int productId)
    {
        return await _context.Movements
            .AsNoTracking()
            .Where(m => m.ProductId == productId)
            .OrderByDescending(m => m.PerformedBy)
            .ToListAsync();
    }

    public async Task<IEnumerable<Movement>> GetByWarehouseIdAsync(int warehouseId)
    {
        return await _context.Movements
            .AsNoTracking()
            .Where(m => m.FromWarehouseId == warehouseId || m.ToWarehouseId == warehouseId)
            .OrderByDescending(m => m.PerformedAt)
            .ToListAsync();
    }
}