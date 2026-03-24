using Inventory.Application.Products.DTO;
using MediatR;

namespace Inventory.Application.Products.Commands;

public sealed record UpdateProductCommand(
    int Id,
    UpdateProductRequest Request
) : IRequest<ProductResponse>;
