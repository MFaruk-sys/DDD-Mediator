using SharedKernel.Entities;
using InventoryService.Domain.ValueObjects;
using System;

namespace InventoryService.Domain.Entities;

public class Product : Entity
{
    public string Name { get; private set; }
    public StockQuantity Stock { get; private set; }

    private Product() { }

    public Product(string name, StockQuantity stock)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Stock = stock?.Validate() ?? throw new ArgumentNullException(nameof(stock));
    }

    public void ReduceStock(int amount)
    {
        Stock = Stock.Reduce(amount);
    }
}