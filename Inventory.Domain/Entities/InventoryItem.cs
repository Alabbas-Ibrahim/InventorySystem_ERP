using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventory.Domain.Common;
using Inventory.Domain.ValueObjects;

namespace Inventory.Domain.Entities
{
    public sealed class InventoryItem : BaseEntity
    {
        public int ProductId { get; private set; }
        public Product Product { get; private set; }   // <-- Navigation property added

        public int WarehouseId { get; private set; }
        public Warehouse Warehouse { get; private set; }  // <-- Navigation property added


        public Quantity OnHand { get; private set; }

        private InventoryItem() { }

        private InventoryItem(int productId, int warehouseId, Quantity initialQuantity)
        {
            if (productId <= 0)
                throw new ArgumentException("Invalid ProductId.");
            if (warehouseId <= 0)
                throw new ArgumentException("Invalid WarehouseId.");

            ProductId = productId;
            WarehouseId = warehouseId;
            OnHand = initialQuantity ?? Quantity.Create(0);
        }

        public static InventoryItem Create(int productId, int warehouseId, Quantity initialQuantity)
            => new InventoryItem(productId, warehouseId, initialQuantity);
        public void Increase(Quantity amount)
        {
            OnHand = OnHand.Add(amount);
        }
        public void Decrease(Quantity amount)
        {
            OnHand = OnHand.Subtract(amount);
        }
    }
}
