using AuthService.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Application.Abstractions;

public interface IAuthDbContext
{
  DbSet<User> Users { get; }
  Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
