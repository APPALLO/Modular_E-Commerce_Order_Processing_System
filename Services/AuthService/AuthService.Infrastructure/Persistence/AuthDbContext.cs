using AuthService.Application.Abstractions;
using AuthService.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Infrastructure.Persistence;

public sealed class AuthDbContext : DbContext, IAuthDbContext
{
  public AuthDbContext(DbContextOptions<AuthDbContext> options) : base(options)
  {
  }

  public DbSet<User> Users => Set<User>();

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    modelBuilder.Entity<User>(b =>
    {
      b.HasKey(x => x.Id);
      b.Property(x => x.UserName).HasMaxLength(100);
      b.Property(x => x.PasswordHash).HasMaxLength(512);
      b.HasIndex(x => x.UserName).IsUnique();
    });
  }
}
