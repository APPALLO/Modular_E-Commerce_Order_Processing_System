using Microsoft.EntityFrameworkCore;
using OrderService.Domain.Orders;
using SharedKernel.Messaging;

namespace OrderService.Application.Abstractions;

public interface IOrderDbContext : IInboxDbContext
{
  DbSet<Order> Orders { get; }
  DbSet<OrderItem> OrderItems { get; }
}
