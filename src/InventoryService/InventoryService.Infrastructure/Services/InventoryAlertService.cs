using Microsoft.Extensions.Logging;
using InventoryService.Domain.Events;
using System.Threading.Tasks;

namespace InventoryService.Infrastructure.Services;

public class InventoryAlertService
{
    private readonly ILogger<InventoryAlertService> _logger;

    public InventoryAlertService(ILogger<InventoryAlertService> logger)
    {
        _logger = logger;
    }

    public Task SendStockAlertAsync(ProductStockUpdatedEvent stockEvent)
    {
        _logger.LogInformation("Sending stock alert for product: ID={ProductId}, Name={ProductName}, Stock={NewStock}", 
            stockEvent.ProductId, stockEvent.ProductName, stockEvent.NewStock);
        // Simulate sending alert (e.g., to monitoring system)
        return Task.CompletedTask;
    }
}