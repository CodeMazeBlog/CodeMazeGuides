namespace CsharpLists;

public class Country(string name)
{
    public string Name { get; } = name;
}

public record CountryRecord(string Name);
