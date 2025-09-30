using System;
using OrderService.Domain.Entities;
using OrderService.Domain.ValueObjects;
using SharedKernel.Entities;

namespace OrderService.Domain.Aggregates;

public class OrderAggregate : Entity
{
    public string CustomerName { get; private set; }
    public Money TotalAmount { get; private set; }

    private OrderAggregate() { } // For EF Core

    public OrderAggregate(string customerName, Money totalAmount)
    {
        CustomerName = customerName ?? throw new ArgumentNullException(nameof(customerName));
        TotalAmount = totalAmount ?? throw new ArgumentNullException(nameof(totalAmount));
    }

    public static OrderAggregate Create(string customerName, decimal amount, string currency)
    {
        var money = new Money(amount, currency);
        return new OrderAggregate(customerName, money);
    }
}