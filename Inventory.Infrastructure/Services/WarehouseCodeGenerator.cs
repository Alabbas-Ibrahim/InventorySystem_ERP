using Inventory.Application.Common.Interfaces;
using Inventory.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Infrastructure.Services;

public sealed class WarehouseCodeGenerator : IWarehouseCodeGenerator
{
    private readonly AppDbContext _context;

    public WarehouseCodeGenerator(AppDbContext context)
    {
        _context = context;
    }

    public async Task<string> NextAsync(CancellationToken ct)
    {
        var next = await _context.Database
            .SqlQuery<int>($"SELECT nextval('\"WarehouseCodeSeq\"')")
            .SingleAsync(ct);

        return $"WH-{next:000000}";
    }
}