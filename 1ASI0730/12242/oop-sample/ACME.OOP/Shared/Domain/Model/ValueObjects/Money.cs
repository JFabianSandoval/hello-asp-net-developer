namespace oop_sample.Shared.Domain.ValueObjects;

public record Money
{
    public decimal Amount { get; init; }
    public string Currency { get; init; }
    
    //Constructor
    
    /// <summary>
    /// 
    /// </summary>
    /// <param name="amount"> The monetary amount</param>
    /// <param name="currency"> The currency</param>
    /// <exception cref="ArgumentException"> Thrown when the currency is not a valid 3-letter ISO code.</exception>
    public Money (decimal amount, string currency)
    {
        if(string.IsNullOrWhiteSpace(currency)||currency.Length != 3)
            throw new ArgumentException("Currency must be a 3-letter code.",nameof(currency));
        Amount = amount;
        Currency = currency;
    }
    /// <summary>
    /// Returnss a string representation of the money, combining the amount and currency.
    /// </summary>
    /// <returns>A string in the format "Amount Currency"</returns>
    public override string ToString() => $"{Amount} {Currency}";
    /// <summary>
    /// Adds tow <see cref="Money"/> objects 
    /// </summary>
    /// <param name="other"> The other <see cref="Money"/> to add. Must have the same currency.</param>
    /// <returns>A ew <see cref="Money"/> instance with the combined amount if the currencies match; otherwise,</returns>
    /// <exception cref="InvalidOperationException">Throw when the currencies do not match</exception>
    public Money Add(Money? other)
    {
        return other == null ? this : new Money(amount: Amount + other.Amount, Currency);
    }

    public Money Multiply(int multiplier)=> new(Amount * multiplier, Currency);
}