using AuthService.Application;
using AuthService.Application.Auth.Commands;
using AuthService.Infrastructure;
using AuthService.Infrastructure.Persistence;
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
  var db = scope.ServiceProvider.GetRequiredService<AuthDbContext>();
  await db.Database.MigrateAsync();
}

app.MapGet("/health", () => Results.Ok(new { Status = "OK" }));

app.MapPost("/auth/register", async (RegisterRequest request, MediatR.IMediator mediator, CancellationToken ct) =>
{
  var userId = await mediator.Send(new RegisterUserCommand(request.UserName, request.Password), ct);
  return Results.Created($"/users/{userId}", new { UserId = userId });
});

app.MapPost("/auth/login", async (LoginRequest request, MediatR.IMediator mediator, CancellationToken ct) =>
{
  var token = await mediator.Send(new LoginUserCommand(request.UserName, request.Password), ct);
  return Results.Ok(new { AccessToken = token, TokenType = "Bearer" });
});

app.Run();

public sealed record RegisterRequest(string UserName, string Password);
public sealed record LoginRequest(string UserName, string Password);
