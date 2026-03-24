namespace Inventory.Application.Products.DTO;

public enum ProductSortBy
{
    Name = 1,
    Sku = 2,
    Id = 3,
    CreatedAt = 4
}

public enum SortDirection
{
    Asc = 1,
    Desc = 2
}
public sealed class SearchProductsRequest
{
    public string? Name { get; init; }
    public string? Sku { get; init; }
    public int? CategoryId { get; init; }
    public bool ActiveOnly { get; init; } = true;

    public ProductSortBy SortBy { get; init; } = ProductSortBy.Name;
    public SortDirection SortDir { get; init; } = SortDirection.Asc;
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 20;
}
