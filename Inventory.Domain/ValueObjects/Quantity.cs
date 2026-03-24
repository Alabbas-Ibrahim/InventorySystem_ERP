using Inventory.Domain.Common;

namespace Inventory.Domain.ValueObjects;

public sealed class Quantity : ValueObject
{
    public decimal Value { get; }

    private Quantity(decimal value)
    {
        Value = value;
    }

    public static Quantity Create(decimal value)
    {
        if (value < 0)
            throw new ArgumentException("Quantity cannot be negative.");
        return new Quantity(value);
    }

    public Quantity Add(Quantity other) => Create(Value + other.Value);
    public Quantity Subtract(Quantity other)
    {
        if (other.Value > Value)
            throw new InvalidOperationException("Cannot subtract more than available quantity.");
        return Create(Value - other.Value);
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value.ToString("0.##");
}
