using System.ComponentModel.DataAnnotations;
using Inventory.Application.Common.Interfaces;
using Inventory.Application.Common.Models;
using Inventory.Application.Warehouses.DTO;
using Inventory.Application.Warehouses.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ValidationException = Inventory.Application.Common.Exceptions.ValidationException;

namespace Inventory.Application.Warehouses.Handlers;

public sealed class SearchWarehousesHandler
    : IRequestHandler<SearchWarehouseQuery, PageResult<WarehouseResponse>>
{
    private readonly IWarehouseRepository _warehouses;

    public SearchWarehousesHandler(IWarehouseRepository warehouses)
    {
        _warehouses = warehouses;
    }
    
    public async Task<PageResult<WarehouseResponse>> Handle(SearchWarehouseQuery query, CancellationToken ct)
    {
        var req = query.Request;

        var q = _warehouses.QueryReadOnly();
        
        if (!string.IsNullOrWhiteSpace(req.Name))
        {
            q = q.Where(w =>
                EF.Functions.ILike(w.Name, $"%{req.Name.Trim()}%"));
        }
        if (req.IsActive.HasValue)
            q = q.Where(w => w.IsActive == req.IsActive.Value);
        
        q = (req.SortBy, req.SortDir) switch
        {
            (WarehouseSortBy.Code, SortDirection.Asc) => q.OrderBy(w => w.Code.Value),
            (WarehouseSortBy.Code, SortDirection.Desc) => q.OrderByDescending(w => w.Code.Value),

            (WarehouseSortBy.Name, SortDirection.Asc) => q.OrderBy(w => w.Name),
            (WarehouseSortBy.Name, SortDirection.Desc) => q.OrderByDescending(w => w.Name),

            (WarehouseSortBy.CreatedAt, SortDirection.Asc) => q.OrderBy(w => w.CreatedAt),
            (WarehouseSortBy.CreatedAt, SortDirection.Desc) => q.OrderByDescending(w => w.CreatedAt),

            _ => q.OrderBy(w => w.Code.Value)
        };
        
        var total = await q.CountAsync(ct);
        var totalPages = (int)Math.Ceiling((double)total / req.PageSize);
        
        if (total == 0 && req.PageNumber != 1)
            throw new ValidationException("PageNumber", "PageNumber out of range.");

        if (total > 0 && req.PageNumber > totalPages)
            throw new ValidationException("PageNumber", "PageNumber out of range.");
        
        var items = await q
            .Skip((req.PageNumber - 1) * req.PageSize)
            .Take(req.PageSize)
            .Select(w => new WarehouseResponse
            {
                Id = w.Id,
                Code = w.Code.Value,
                Name = w.Name,
                IsActive = w.IsActive
            })
            .ToListAsync(ct);

        return new PageResult<WarehouseResponse>
        {
            Items = items,
            TotalCount = total,
            PageNumber = req.PageNumber,
            PageSize = req.PageSize
        };
    }
}
