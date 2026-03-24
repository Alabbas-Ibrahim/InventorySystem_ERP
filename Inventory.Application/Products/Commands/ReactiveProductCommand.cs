using Inventory.Application.Products.DTO;
using MediatR;

namespace Inventory.Application.Products.Commands;

public sealed record ReactivateProductCommand(int Id)
    : IRequest<ProductResponse>;