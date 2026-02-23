using MediatR;
using Microsoft.EntityFrameworkCore;
using OrderService.Application;
using OrderService.Application.Orders.Commands;
using OrderService.Infrastructure;
using OrderService.Infrastructure.Persistence;
using Serilog;
using SharedKernel.Correlation;
using SharedKernel.Logging;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCorrelationId();
builder.AddSharedSerilog();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

app.UseCorrelationId();
app.UseSerilogRequestLogging();

using (var scope = app.Services.CreateScope())
{
  var db = scope.ServiceProvider.GetRequiredService<OrderDbContext>();
  await db.Database.MigrateAsync();
}

app.MapGet("/health", () => Results.Ok(new { Status = "OK" }));

app.MapPost("/orders", async (CreateOrderRequest request, HttpContext httpContext, IMediator mediator, CancellationToken ct) =>
{
  var customerId = request.CustomerId;
  if (httpContext.Request.Headers.TryGetValue("X-User-Id", out var userIdHeader) &&
      Guid.TryParse(userIdHeader.ToString(), out var parsed))
  {
    customerId = parsed;
  }

  var orderId = await mediator.Send(new CreateOrderCommand(
    CustomerId: customerId,
    Items: request.Items.Select(i => new CreateOrderItem(i.ProductId, i.Quantity, i.UnitPrice)).ToList()
  ), ct);

  return Results.Accepted($"/orders/{orderId}", new { OrderId = orderId });
});

app.MapGet("/orders/{orderId:guid}", async (Guid orderId, OrderDbContext db, CancellationToken ct) =>
{
  var order = await db.Orders.Include(x => x.Items).SingleOrDefaultAsync(x => x.Id == orderId, ct);
  return order is null ? Results.NotFound() : Results.Ok(order);
});

app.Run();

public sealed record CreateOrderRequest(Guid CustomerId, IReadOnlyList<CreateOrderRequestItem> Items);
public sealed record CreateOrderRequestItem(Guid ProductId, int Quantity, decimal UnitPrice);
