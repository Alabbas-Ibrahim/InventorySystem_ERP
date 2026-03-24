using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventory.Domain.Common;

namespace Inventory.Domain.ValueObjects
{
    public sealed class Sku : ValueObject
    {
        public string Value { get; }

        private Sku(string value)
        {
            Value = value.Trim().ToUpperInvariant();
        }

        public static Sku Create(string value)
        {
            if (string.IsNullOrEmpty(value))
                throw new ArgumentException("SKU cannot be empty.");
            if (value.Length > 20)
                throw new ArgumentException("SKU cannot exceed 20 characters.");
            return new Sku(value);
        }
        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Value;
        }
        public override string ToString() => Value;
    }
}
