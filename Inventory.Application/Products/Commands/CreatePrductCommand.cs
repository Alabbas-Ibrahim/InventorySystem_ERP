using Inventory.Application.Products.DTO;
using MediatR;

namespace Inventory.Application.Products.Commands;

public sealed record CreateProductCommand(CreateProductRequest Request)
: IRequest<ProductResponse>;