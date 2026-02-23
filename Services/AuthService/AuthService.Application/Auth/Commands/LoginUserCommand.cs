using AuthService.Application.Abstractions;
using AuthService.Domain.Users;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Application.Auth.Commands;

public sealed record LoginUserCommand(string UserName, string Password) : IRequest<string>;

public sealed class LoginUserCommandHandler : IRequestHandler<LoginUserCommand, string>
{
  private readonly IAuthDbContext _dbContext;
  private readonly IPasswordHasher<User> _passwordHasher;
  private readonly IJwtTokenGenerator _jwtTokenGenerator;

  public LoginUserCommandHandler(IAuthDbContext dbContext, IPasswordHasher<User> passwordHasher, IJwtTokenGenerator jwtTokenGenerator)
  {
    _dbContext = dbContext;
    _passwordHasher = passwordHasher;
    _jwtTokenGenerator = jwtTokenGenerator;
  }

  public async Task<string> Handle(LoginUserCommand request, CancellationToken cancellationToken)
  {
    var userName = request.UserName?.Trim();
    if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(request.Password))
    {
      throw new ArgumentException("Username and password are required.");
    }

    var user = await _dbContext.Users.SingleOrDefaultAsync(x => x.UserName == userName, cancellationToken);
    if (user is null)
    {
      throw new UnauthorizedAccessException("Invalid credentials.");
    }

    var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
    if (result == PasswordVerificationResult.Failed)
    {
      throw new UnauthorizedAccessException("Invalid credentials.");
    }

    return _jwtTokenGenerator.Generate(user);
  }
}
