using Microsoft.EntityFrameworkCore;
using PaymentService.Application;
using PaymentService.Infrastructure;
using PaymentService.Infrastructure.Persistence;
using Serilog;
using SharedKernel.Correlation;
using SharedKernel.Logging;
using SharedKernel.Resilience;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCorrelationId();
builder.AddSharedSerilog();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddHttpClient("PaymentProvider").AddDefaultRetryPolicy();

var app = builder.Build();

app.UseCorrelationId();
app.UseSerilogRequestLogging();

using (var scope = app.Services.CreateScope())
{
  var db = scope.ServiceProvider.GetRequiredService<PaymentDbContext>();
  await db.Database.MigrateAsync();
}

app.MapGet("/health", () => Results.Ok(new { Status = "OK" }));

app.Run();
