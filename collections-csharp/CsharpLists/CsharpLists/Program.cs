using CsharpLists;

List<Country> countryObjects = [new Country("Italy")];
List<CountryRecord> countryRecords = [new CountryRecord("Italy")];

Console.WriteLine(countryObjects.Contains(new Country("Italy")));
Console.WriteLine(countryRecords.Contains(new CountryRecord("Italy")));

var numbers = new List<int>();
var capacity = numbers.Capacity;
Console.WriteLine($"Count: {numbers.Count}, Capacity: {capacity}");

for (var i = 1; i <= 20; i++)
{
    numbers.Add(i);

    if (numbers.Capacity != capacity)
    {
        capacity = numbers.Capacity;
        Console.WriteLine($"Count: {numbers.Count}, Capacity: {capacity}");
    }
}

var countries = new List<string>(200);
Console.WriteLine($"Count: {countries.Count}, Capacity: {countries.Capacity}");
