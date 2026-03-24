using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventory.Domain.Entities;

namespace Inventory.Application.Common.Interfaces
{
    public interface IMovementRepository
    {
        Task AddAsync(Movement movement);
        Task<IEnumerable<Movement>> GetByProductIdAsync(int productId);
        Task<IEnumerable<Movement>> GetByWarehouseIdAsync(int warehouseId);
    }
}
