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
    public class TransferStockService
    {
        private readonly IInventoryRepository _inventoryRepo;
        private readonly IMovementRepository _movementRepo;
        private readonly IUnitOfWork _uow;

        public TransferStockService(
            IInventoryRepository inventoryRepo,
            IMovementRepository movementRepo,
            IUnitOfWork uow)
        {
            _inventoryRepo = inventoryRepo;
            _movementRepo = movementRepo;
            _uow = uow;
        }

        public async Task Handle(int productId, int fromWarehouseId, int toWarehouseId, decimal quantity, string preformedBy,
            string? reason = null, string? reference = null)
        {
            if (fromWarehouseId == toWarehouseId)
                throw new ArgumentException("Source and destination warehouses cannot be the same.");

            var qtn = Quantity.Create(quantity);
            var source = await _inventoryRepo.GetByProductAndWarehouseAsync(productId,fromWarehouseId);
            if (source is null)
            {
                throw new InvalidOperationException("Source inventory not found.");
            }
            source.Decrease(qtn);
            await _inventoryRepo.UpdateAsync(source);
            
            var destination = await _inventoryRepo.GetByProductAndWarehouseAsync(productId,toWarehouseId);
            if (destination is null)
            {
                var inventoryItem = InventoryItem.Create(productId,toWarehouseId,qtn);
                    await _inventoryRepo.AddAsync(inventoryItem);
            }
            else
            {
                destination.Increase(qtn);
                await _inventoryRepo.UpdateAsync(destination);
            }

            var movement = Movement.CreateTransfer(productId, fromWarehouseId, toWarehouseId, qtn, preformedBy, reason,
                reference);
            await _movementRepo.AddAsync(movement);

            await _uow.SaveChangesAsync();
        }

    }
}
