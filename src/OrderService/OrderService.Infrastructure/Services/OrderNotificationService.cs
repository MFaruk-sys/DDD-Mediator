using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using OrderService.Domain.Events;

namespace OrderService.Infrastructure.Services;

public class OrderNotificationService
{
    private readonly ILogger<OrderNotificationService> _logger;

    public OrderNotificationService(ILogger<OrderNotificationService> logger)
    {
        _logger = logger;
    }

    public Task NotifyOrderCreatedAsync(OrderCreatedEvent orderEvent)
    {
        _logger.LogInformation("Notifying order created: ID={OrderId}, Customer={CustomerName}", 
            orderEvent.OrderId, orderEvent.CustomerName);
        // Simulate sending notification (e.g., email or message queue)
        return Task.CompletedTask;
    }
}