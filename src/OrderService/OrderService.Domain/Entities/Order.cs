using System;
using OrderService.Domain.ValueObjects;
using SharedKernel.Entities;

namespace OrderService.Domain.Entities;

public class Order : Entity
{
    public string CustomerName { get; private set; }
    public Money TotalAmount { get; private set; }

    private Order() { }

    public Order(string customerName, Money totalAmount)
    {
        CustomerName = customerName ?? throw new ArgumentNullException(nameof(customerName));
        TotalAmount = totalAmount?.Validate() ?? throw new ArgumentNullException(nameof(totalAmount));
    }
}