using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderSystem.Application.Features.Products.Commands;
using OrderSystem.Application.Features.Products.DTOs;
using OrderSystem.Application.Features.Products.Queries;

namespace OrderSystem.API.Controllers;

public class ProductsController : ApiControllerBase
{
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<int>> Create(CreateProductCommand command)
    {
        return await Mediator.Send(command);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ProductDto>> Get(int id)
    {
        var product = await Mediator.Send(new GetProductByIdQuery { Id = id });
        
        if (product == null)
            return NotFound();

        return product;
    }
}
