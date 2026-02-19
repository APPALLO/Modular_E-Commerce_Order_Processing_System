using OrderSystem.Domain.Entities;

namespace OrderSystem.Application.Common.Interfaces;

public interface IJwtTokenGenerator
{
    string GenerateToken(User user);
}
