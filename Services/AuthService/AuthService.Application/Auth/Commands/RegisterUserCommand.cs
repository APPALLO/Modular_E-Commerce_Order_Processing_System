using AuthService.Application.Abstractions;
using AuthService.Domain.Users;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Application.Auth.Commands;

public sealed record RegisterUserCommand(string UserName, string Password) : IRequest<Guid>;

public sealed class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, Guid>
{
  private readonly IAuthDbContext _dbContext;
  private readonly IPasswordHasher<User> _passwordHasher;

  public RegisterUserCommandHandler(IAuthDbContext dbContext, IPasswordHasher<User> passwordHasher)
  {
    _dbContext = dbContext;
    _passwordHasher = passwordHasher;
  }

  public async Task<Guid> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
  {
    if (string.IsNullOrWhiteSpace(request.UserName) || string.IsNullOrWhiteSpace(request.Password))
    {
      throw new ArgumentException("Username and password are required.");
    }

    var normalized = request.UserName.Trim().ToUpperInvariant();
    var exists = await _dbContext.Users.AnyAsync(x => x.UserName.ToUpper() == normalized, cancellationToken);
    if (exists)
    {
      throw new InvalidOperationException("Username already exists.");
    }

    var user = new User
    {
      Id = Guid.NewGuid(),
      UserName = request.UserName.Trim(),
      CreatedUtc = DateTime.UtcNow,
      PasswordHash = string.Empty
    };

    user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);
    _dbContext.Users.Add(user);
    await _dbContext.SaveChangesAsync(cancellationToken);

    return user.Id;
  }
}
