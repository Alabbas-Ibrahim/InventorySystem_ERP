using Inventory.Application.Products.DTO;
using MediatR;

namespace Inventory.Application.Products.Commands;

public sealed record DeactiveProductCommand(int Id) : IRequest<ProductResponse>;