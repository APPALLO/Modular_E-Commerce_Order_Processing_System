using Microsoft.EntityFrameworkCore;
using OrderSystem.Application.Common.Interfaces;
using OrderSystem.Domain.Enums;

namespace OrderSystem.API.Workers;

public class OrderTimeoutWorker : BackgroundService
{
    private readonly ILogger<OrderTimeoutWorker> _logger;
    private readonly IServiceScopeFactory _serviceScopeFactory;

    public OrderTimeoutWorker(ILogger<OrderTimeoutWorker> logger, IServiceScopeFactory serviceScopeFactory)
    {
        _logger = logger;
        _serviceScopeFactory = serviceScopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("OrderTimeoutWorker started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using (var scope = _serviceScopeFactory.CreateScope())
                {
                    var context = scope.ServiceProvider.GetRequiredService<IApplicationDbContext>();
                    
                    var timeoutThreshold = DateTime.UtcNow.AddMinutes(-30);

                    var pendingOrders = await context.Orders
                        .Include(o => o.Items)
                        .Where(o => o.Status == OrderStatus.Pending && o.Created < timeoutThreshold)
                        .ToListAsync(stoppingToken);

                    if (pendingOrders.Any())
                    {
                        _logger.LogInformation("Found {Count} timed out orders.", pendingOrders.Count);

                        foreach (var order in pendingOrders)
                        {
                            order.CancelOrder();
                            
                            // Restore stock
                            foreach (var item in order.Items)
                            {
                                var product = await context.Products.FindAsync(new object[] { item.ProductId }, stoppingToken);
                                if (product != null)
                                {
                                    product.UpdateStock(item.Quantity);
                                }
                            }
                            
                            _logger.LogInformation("Order {OrderId} cancelled due to timeout.", order.Id);
                        }

                        await context.SaveChangesAsync(stoppingToken);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred in OrderTimeoutWorker.");
            }

            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
        }
    }
}
