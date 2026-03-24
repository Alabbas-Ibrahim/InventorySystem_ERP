namespace Inventory.Application.Products.DTO;

public class CreateProductRequest
{
    public string Sku { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string Unit { get; init; } = string.Empty;
    public int? CategoryId { get; init; }
}