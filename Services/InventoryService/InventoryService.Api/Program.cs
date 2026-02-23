using InventoryService.Application;
using InventoryService.Domain.Inventory;
using InventoryService.Infrastructure;
using InventoryService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Serilog;
using SharedKernel.Correlation;
using SharedKernel.Logging;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCorrelationId();
builder.AddSharedSerilog();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

app.UseCorrelationId();
app.UseSerilogRequestLogging();

using (var scope = app.Services.CreateScope())
{
  var db = scope.ServiceProvider.GetRequiredService<InventoryDbContext>();
  await db.Database.MigrateAsync();
}

app.MapGet("/health", () => Results.Ok(new { Status = "OK" }));

app.MapPost("/inventory/seed", async (IReadOnlyList<SeedInventoryRequest> items, InventoryDbContext db, CancellationToken ct) =>
{
  foreach (var i in items)
  {
    var existing = await db.InventoryItems.SingleOrDefaultAsync(x => x.ProductId == i.ProductId, ct);
    if (existing is null)
    {
      db.InventoryItems.Add(new InventoryItem
      {
        ProductId = i.ProductId,
        AvailableQuantity = i.AvailableQuantity,
        ReservedQuantity = 0,
        UpdatedUtc = DateTime.UtcNow
      });
    }
    else
    {
      existing.AvailableQuantity = i.AvailableQuantity;
      existing.UpdatedUtc = DateTime.UtcNow;
    }
  }

  await db.SaveChangesAsync(ct);
  return Results.Ok();
});

app.MapGet("/inventory/{productId:guid}", async (Guid productId, InventoryDbContext db, CancellationToken ct) =>
{
  var item = await db.InventoryItems.SingleOrDefaultAsync(x => x.ProductId == productId, ct);
  return item is null ? Results.NotFound() : Results.Ok(item);
});

app.Run();

public sealed record SeedInventoryRequest(Guid ProductId, int AvailableQuantity);
