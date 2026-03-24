namespace Inventory.Application.Warehouses.DTO;
public enum WarehouseSortBy
{
    Code = 1,
    Name = 2,
    CreatedAt = 3
}

public enum SortDirection
{
    Asc = 1,
    Desc = 2
}
public class SearchWarehouseRequest
{
    public string? Name { get; init; }
    public bool? IsActive { get; init; }

    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 20;

    public WarehouseSortBy SortBy { get; init; } = WarehouseSortBy.Code;
    public SortDirection SortDir { get; init; } = SortDirection.Asc;
}