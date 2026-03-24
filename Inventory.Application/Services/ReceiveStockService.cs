using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventory.Application.Common.Interfaces;
using Inventory.Domain.Entities;
using Inventory.Domain.ValueObjects;

namespace Inventory.Application.Services
{
    public class ReceiveStockService
    {
      private readonly IInventoryRepository _inventoryRepo;
      private readonly IMovementRepository _movementRepo;
      private readonly IUnitOfWork _uow;

        public ReceiveStockService(IInventoryRepository inventoryRepo, IMovementRepository movementRepo, IUnitOfWork uow)
        {
            _inventoryRepo = inventoryRepo;
            _movementRepo = movementRepo;
            _uow = uow;
        }
        //public async Task HandleAsync(int productId, int warehouseId, decimal quantityValue, string performedBy, string? reason = null, string? reference = null)

        public async Task HandleAsync(int productId,int warehouseId,Decimal quantity, string performedBy, string? reason = null, string? reference = null)
        {
            var qtn = Quantity.Create(quantity);

            var item = await _inventoryRepo.GetByProductAndWarehouseAsync(productId, warehouseId);

            if(item == null)
            {
                item = InventoryItem.Create(productId, warehouseId, qtn);
                await _inventoryRepo.AddAsync(item);
            }
            else
            {
                item.Increase(qtn);
                await _inventoryRepo.UpdateAsync(item);
            }

            var movement = Movement.CreateReceive(productId, warehouseId, qtn, performedBy, reason, reference);
            await _movementRepo.AddAsync(movement);
                 
            await _uow.SaveChangesAsync();
        }
    }
}
