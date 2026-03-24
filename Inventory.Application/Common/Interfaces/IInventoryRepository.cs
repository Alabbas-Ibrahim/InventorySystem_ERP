using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventory.Domain.Entities;

namespace Inventory.Application.Common.Interfaces
{
    public interface IInventoryRepository
    {
        Task<InventoryItem?> GetByProductAndWarehouseAsync(int productId, int warehouseId);
        Task AddAsync(InventoryItem item);
        Task UpdateAsync(InventoryItem item);
        Task<bool> ProductHasAnyStock(int productId);
        public Task<bool> WarehouseHasAnyStockAsync(int warehouseId, CancellationToken ct);

    }
}
