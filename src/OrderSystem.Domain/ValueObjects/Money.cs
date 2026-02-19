using OrderSystem.Domain.Common;

namespace OrderSystem.Domain.ValueObjects;

public class Money : ValueObject
{
    public string Currency { get; private set; }
    public decimal Amount { get; private set; }

    public Money(decimal amount, string currency)
    {
        Amount = amount;
        Currency = currency;
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Amount;
        yield return Currency;
    }
}
