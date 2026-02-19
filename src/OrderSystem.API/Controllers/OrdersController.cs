using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderSystem.Application.Features.Orders.Commands;

namespace OrderSystem.API.Controllers;

[Authorize]
public class OrdersController : ApiControllerBase
{
    [HttpPost]
    public async Task<ActionResult<int>> Create(CreateOrderCommand command)
    {
        return await Mediator.Send(command);
    }
}
