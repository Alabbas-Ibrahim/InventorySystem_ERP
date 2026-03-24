using Inventory.Application.Common.Exceptions;
using Inventory.Application.Common.Interfaces;
using Inventory.Application.Common.Models;
using Inventory.Application.Products.DTO;
using Inventory.Application.Products.Queries;
using Microsoft.EntityFrameworkCore;

using MediatR;

namespace Inventory.Application.Products.Handlers;

public sealed class SearchProductHandler : IRequestHandler<SearchProductsQuery, PageResult<ProductResponse>>
{
    private readonly IProductRepository _products;

    public SearchProductHandler(IProductRepository products)
    {
        _products = products;
    }

    public async Task<PageResult<ProductResponse>> Handle(SearchProductsQuery query, CancellationToken cancellationToken)
    {
        var req = query.Request;

        var productsQuery = _products.QueryAllReadOnly()
            .Where(p => !p.IsDeleted);

        if (!string.IsNullOrWhiteSpace(req.Name) || !string.IsNullOrWhiteSpace(req.Sku))
        {
            productsQuery = productsQuery.Where(p => 
                (req.Name != null && EF.Functions.ILike(p.Name,$"%{req.Name.Trim()}%")) ||
                (req.Sku != null && EF.Functions.ILike(p.Sku.Value,$"%{req.Sku.Trim()}%"))
            );
        }
        if (req.CategoryId.HasValue)
            productsQuery = productsQuery.Where(p => p.CategoryId == req.CategoryId);

        if (req.ActiveOnly)
            productsQuery = productsQuery.Where(p => p.IsActive);


        #region Sorting&Pagination

        productsQuery = (req.SortBy, req.SortDir) switch
        {
            (ProductSortBy.Name, SortDirection.Asc)  => productsQuery.OrderBy(p => p.Name),
            (ProductSortBy.Name, SortDirection.Desc) => productsQuery.OrderByDescending(p => p.Name),

            (ProductSortBy.Sku, SortDirection.Asc)   => productsQuery.OrderBy(p => p.Sku.Value),
            (ProductSortBy.Sku, SortDirection.Desc)  => productsQuery.OrderByDescending(p => p.Sku.Value),
            
            (ProductSortBy.CreatedAt, SortDirection.Asc)  => productsQuery.OrderBy(p => p.CreatedAt),
            (ProductSortBy.CreatedAt, SortDirection.Desc) => productsQuery.OrderByDescending(p => p.CreatedAt),

            (ProductSortBy.Id, SortDirection.Asc)    => productsQuery.OrderBy(p => p.Id),
            (ProductSortBy.Id, SortDirection.Desc)   => productsQuery.OrderByDescending(p => p.Id),
            _=> productsQuery.OrderBy(p => p.Name)
        };
        
        var items = await productsQuery
            .OrderBy(p => p.Name)
            .Skip((req.PageNumber - 1) * req.PageSize)
            .Take(req.PageSize)
            .Select(p => new ProductResponse
            {
                Id = p.Id,
                Sku = p.Sku.Value,
                Name = p.Name,
                Unit = p.Unit,
                CategoryId = p.CategoryId,
                IsActive = p.IsActive
            })
            .ToListAsync(cancellationToken);

            #endregion
            
        var totalCount = await productsQuery.CountAsync(cancellationToken);
        var totalPages = (int)Math.Ceiling((double)totalCount / req.PageSize);

        if (totalCount == 0 && req.PageNumber != 1)
        {
            throw new ValidationException("pageNumber","PageNumber out of range");
        }
        if (totalCount > 0 && req.PageNumber > totalPages)
            throw new Exception("PageNumber out of range.");
        
        return new PageResult<ProductResponse>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = req.PageNumber,
            PageSize = req.PageSize,
            
        };
    }
}