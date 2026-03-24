using Inventory.Application.Common.Models;
using Inventory.Application.Products.DTO;
using MediatR;

namespace Inventory.Application.Products.Queries;

public sealed record SearchProductsQuery(SearchProductsRequest Request) : IRequest<PageResult<ProductResponse>>;