namespace ComparingTwoJsonObjects;

public class Price
{
    public decimal Amount { get; set; }
    public string? Currency { get; set; }

    public override bool Equals(object? obj)
    {
        return obj is Price price && Amount == price.Amount && Currency == price.Currency;
    }

    public override int GetHashCode() => HashCode.Combine(Amount, Currency);
}