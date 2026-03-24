using Inventory.Application.Products.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.API.Controller;

public class ProductController:ControllerBase
{

    private readonly ISender _sender;

    public ProductController(ISender sender)
    {
        _sender = sender;
    }


    [HttpGet]
    public async Task<IActionResult> GetAll(GetAllProductsQuery query)
    {
        var res = await _sender.Send(query);
        return Ok(res);
    }
}