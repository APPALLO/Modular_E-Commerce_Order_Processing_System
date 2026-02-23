using AuthService.Domain.Users;

namespace AuthService.Application.Abstractions;

public interface IJwtTokenGenerator
{
  string Generate(User user);
}
