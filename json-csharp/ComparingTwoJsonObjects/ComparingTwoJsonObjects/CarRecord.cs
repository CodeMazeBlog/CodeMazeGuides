namespace ComparingTwoJsonObjects;

public record PriceRecord(decimal Amount, string Currency);

public record CarRecord(string Name, string Make, string Model, PriceRecord? Price);
