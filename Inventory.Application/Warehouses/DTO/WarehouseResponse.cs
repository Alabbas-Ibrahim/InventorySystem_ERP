namespace Inventory.Application.Warehouses.DTO;

public sealed class WarehouseResponse
{
    public int Id { get; init; }
    public string Code { get; init; } = default!;
    public string Name { get; init; } = default!;
    public bool IsActive { get; init; }
}