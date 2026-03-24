using Inventory.Application.Products.DTO;
using MediatR;

namespace Inventory.Application.Products.Queries;

public sealed record GetAllProductsQuery : IRequest<IEnumerable<ProductResponse>>;