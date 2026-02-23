using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using SharedKernel.Correlation;
using SharedKernel.Logging;
using Yarp.ReverseProxy.Transforms;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCorrelationId();
builder.AddSharedSerilog();

var jwtSection = builder.Configuration.GetSection("Jwt");
var issuer = jwtSection["Issuer"] ?? throw new InvalidOperationException("Jwt:Issuer is required.");
var audience = jwtSection["Audience"] ?? throw new InvalidOperationException("Jwt:Audience is required.");
var signingKey = jwtSection["SigningKey"] ?? throw new InvalidOperationException("Jwt:SigningKey is required.");

builder.Services
  .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
  .AddJwtBearer(options =>
  {
    options.TokenValidationParameters = new TokenValidationParameters
    {
      ValidateIssuer = true,
      ValidIssuer = issuer,
      ValidateAudience = true,
      ValidAudience = audience,
      ValidateIssuerSigningKey = true,
      IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey)),
      ValidateLifetime = true,
      ClockSkew = TimeSpan.FromSeconds(30)
    };
  });

builder.Services.AddAuthorization(options =>
{
  options.AddPolicy("Authenticated", policy => policy.RequireAuthenticatedUser());
});

builder.Services
  .AddReverseProxy()
  .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"))
  .AddTransforms(transforms =>
  {
    transforms.AddRequestTransform(transformContext =>
    {
      var userId = transformContext.HttpContext.User.FindFirstValue(JwtRegisteredClaimNames.Sub)
        ?? transformContext.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);

      if (!string.IsNullOrWhiteSpace(userId) && !transformContext.ProxyRequest.Headers.Contains("X-User-Id"))
      {
        transformContext.ProxyRequest.Headers.Add("X-User-Id", userId);
      }

      if (transformContext.HttpContext.Request.Headers.TryGetValue(CorrelationIdMiddleware.HeaderName, out var correlationId) &&
          !transformContext.ProxyRequest.Headers.Contains(CorrelationIdMiddleware.HeaderName))
      {
        transformContext.ProxyRequest.Headers.Add(CorrelationIdMiddleware.HeaderName, correlationId.ToString());
      }

      return ValueTask.CompletedTask;
    });
  });

var app = builder.Build();

app.UseCorrelationId();
app.UseSerilogRequestLogging();

app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/health", () => Results.Ok(new { Status = "OK" }));

app.MapReverseProxy();

app.Run();
