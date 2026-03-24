using Inventory.Domain.Common;

namespace Inventory.Domain.Entities;

public sealed class Category : BaseEntity
{
    public string Name { get; private set; }
    public bool IsActive { get; private set; }

    private Category() {}

    public Category(string name)
    {
        Name = name;
        IsActive = true;
    }

    public void Deactivate() => IsActive = false;
}
