using System;

namespace InventoryService.Domain.Events;

public record ProductStockUpdatedEvent(Guid ProductId, string ProductName, int NewStock);