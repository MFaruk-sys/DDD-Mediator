using System;
using InventoryService.Domain.Entities;
using InventoryService.Domain.ValueObjects;
using SharedKernel.Entities;

namespace InventoryService.Domain.Aggregates;

public class ProductAggregate : Entity
{
    public string Name { get; private set; }
    public StockQuantity Stock { get; private set; }

    private ProductAggregate() { }

    public ProductAggregate(string name, StockQuantity stock)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Stock = stock ?? throw new ArgumentNullException(nameof(stock));
    }

    public static ProductAggregate Create(string name, int stock)
    {
        var stockQuantity = new StockQuantity(stock);
        return new ProductAggregate(name, stockQuantity);
    }

    public void ReduceStock(int amount)
    {
        Stock = Stock.Reduce(amount);
    }
}