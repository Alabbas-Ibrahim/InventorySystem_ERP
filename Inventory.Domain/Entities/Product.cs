using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using Inventory.Domain.Common;
using Inventory.Domain.ValueObjects;

namespace Inventory.Domain.Entities
{
    public sealed class Product : BaseEntity
    {
        public Sku Sku { get; private set; }
        public string Name { get; private set; }
        public string Unit { get; private set; }
        public int? CategoryId { get; private set; }
        public Category? Category { get; private set; }
        public bool IsActive { get; private set; }
        public bool IsDeleted { get; private set; }
        public DateTime? DeletedAt { get; private set; }
        public string? DeletedBy { get; private set; }

        public List<InventoryItem> InventoryItems { get; private set; }

        private Product(){}

        private Product(Sku sku,string name, string unit,int? categoryId = null)
        {
            if (string.IsNullOrEmpty(name))
            {
                throw new ArgumentException("Product name cannot be empty.");
            }
            if (string.IsNullOrEmpty(unit))
            {
                throw new ArgumentException("Unit cannot be empty.");
            }
            Sku = sku;
            Name = name.Trim();
            Unit = unit.Trim();
            CategoryId = categoryId;
            IsActive = true;
        }


        
        public static Product Create(Sku sku,string name, string unit, int? categoryId = null)
            => new Product(sku, name, unit, categoryId);

        public void UpdateDetails(string name, string unit, int? categoryId = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Product name cannot be empty.");
            if (string.IsNullOrWhiteSpace(unit))
                throw new ArgumentException("Unit cannot be empty.");
            Name = name.Trim();
            Unit = unit.Trim();
            CategoryId = categoryId;
        }
        public void Deactivate() => IsActive = false;
        public void Activate() => IsActive = true;
        
        public void Delete(string deletedBy)
        {
            if (IsDeleted) return;

            IsDeleted = true;
            IsActive = false;
            DeletedAt = DateTime.UtcNow;
            DeletedBy = deletedBy;
        }
    }
}
