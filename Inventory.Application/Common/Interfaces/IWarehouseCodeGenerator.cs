namespace Inventory.Application.Common.Interfaces;

public interface IWarehouseCodeGenerator
{
    Task<string> NextAsync(CancellationToken ct);
}