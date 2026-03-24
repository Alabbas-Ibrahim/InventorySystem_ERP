namespace Inventory.Application.Products.DTO;

public sealed class UpdateProductRequest
{
    public string? Name { get; init; }
    public string? Unit { get; init; }
    public int? CategoryId { get; init; }
}
