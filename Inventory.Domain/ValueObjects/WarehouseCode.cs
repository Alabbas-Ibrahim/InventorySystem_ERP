using Inventory.Domain.Common;

namespace Inventory.Domain.ValueObjects;

public sealed class WarehouseCode 
{
    public string Value { get; }

    private WarehouseCode(string value)
    {
        Value = value.Trim().ToUpperInvariant();
    }

    public static WarehouseCode Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Warehouse code cannot be empty.");
        if (value.Length > 10)
            throw new ArgumentException("Warehouse code cannot exceed 10 characters.");
        return new WarehouseCode(value);
    }

    protected IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value;
}
