using Inventory.Application.Products.DTO;
using MediatR;

namespace Inventory.Application.Products.Queries;

public record GetProductByIdQuery(int Id) : IRequest<ProductResponse>;