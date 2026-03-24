using Inventory.Application.Common.Interfaces;
using Inventory.Domain.Entities;
using Inventory.Domain.ValueObjects;

namespace Inventory.Application.Services
{
    public class ShipStockService
    {
        private readonly IInventoryRepository _inventoryRepo;
        private readonly IMovementRepository _movementRepo;
        private readonly IUnitOfWork _uow;

        public ShipStockService(IInventoryRepository inventoryRepo, IMovementRepository movementRepo, IUnitOfWork uow)
        {
            _inventoryRepo = inventoryRepo;
            _movementRepo = movementRepo;
            _uow = uow;
        }

        public async Task Handle(int productId, int warehouseId, decimal quantity,string preformedBy,
            string? reason = null,string? reference = null)
        {
            var qtn = Quantity.Create(quantity);
            var item = await _inventoryRepo.GetByProductAndWarehouseAsync(productId, warehouseId);
            if (item == null)
            {
                throw new InvalidOperationException("cannot ship: Item not found");
            }
            item.Decrease(qtn);
            await _inventoryRepo.UpdateAsync(item);
            
            var movement = Movement.CreateShip(productId, warehouseId, qtn, preformedBy, reason, reference);
            await _movementRepo.AddAsync(movement);

            await _uow.SaveChangesAsync();
        }
    }
}
