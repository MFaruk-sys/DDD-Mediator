using System;

namespace OrderService.Domain.ValueObjects;

public record Money(decimal Amount, string Currency)
{
    public Money() : this(0, "USD") { }

    public Money Validate()
    {
        if (Amount < 0) throw new ArgumentException("Amount cannot be negative.");
        if (string.IsNullOrWhiteSpace(Currency)) throw new ArgumentNullException(nameof(Currency));
        return this;
    }
}