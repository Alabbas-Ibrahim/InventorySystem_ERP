namespace Inventory.Application.Products.DTO;

public sealed class ProductResponse
{
    public int Id { get; init; }
    public string Sku { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string Unit { get; init; } = string.Empty;
    public bool IsActive { get; init; }
    public int? CategoryId { get; init; }
}