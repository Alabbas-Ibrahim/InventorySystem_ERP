using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventory.Domain.Common;
using Inventory.Domain.ValueObjects;

namespace Inventory.Domain.Entities
{
    public sealed class Warehouse : BaseEntity
    {
        public WarehouseCode Code { get; private set; }
        public string Name { get; private set; }
        public bool IsActive { get; private set; }
        public List<InventoryItem> InventoryItems { get; private set; }
        
        private Warehouse () {}

        private Warehouse(WarehouseCode code,string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                throw new ArgumentException("warehouse name cannot be empty.");
            }
            Code = code;
            Name = name;
            IsActive = true;
        }
        public static Warehouse Create(WarehouseCode code, string name)
            => new Warehouse(code, name);
        public void Rename(string newName)
        {
            if (string.IsNullOrWhiteSpace(newName))
                throw new ArgumentException("Warehouse name cannot be empty.");
            Name = newName.Trim();
        }

        public void Activate() => IsActive = true;
        public void Deactivate() => IsActive = false;
    }
}
