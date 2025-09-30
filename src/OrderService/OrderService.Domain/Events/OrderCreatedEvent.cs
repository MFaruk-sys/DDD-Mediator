using System;

namespace OrderService.Domain.Events;

public record OrderCreatedEvent(Guid OrderId, string CustomerName, decimal TotalAmount);