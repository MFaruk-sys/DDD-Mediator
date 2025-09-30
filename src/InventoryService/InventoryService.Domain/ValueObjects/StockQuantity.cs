using System;

namespace InventoryService.Domain.ValueObjects;

public record StockQuantity(int Value)
{
    public StockQuantity() : this(0) { }

    public StockQuantity Validate()
    {
        if (Value < 0) throw new ArgumentException("Stock quantity cannot be negative.");
        return this;
    }

    public StockQuantity Reduce(int amount)
    {
        if (amount > Value) throw new InvalidOperationException("Insufficient stock.");
        return new StockQuantity(Value - amount);
    }
}