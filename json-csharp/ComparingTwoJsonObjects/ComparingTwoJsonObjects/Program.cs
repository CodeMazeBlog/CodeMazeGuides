using System.Text.Json.Nodes;
using ComparingTwoJsonObjects;

var comparison = new JsonComparison();

PrintResult(comparison.CompareJsonObjectsUsingJsonNode());
PrintResult(comparison.CompareJsonObjectsUsingDeepEquals());
PrintResult(comparison.CompareDeserializedJsonObjects());
PrintResult(comparison.CompareJsonObjectsUsingLinq());

var first = JsonNode.Parse("""{ "model": "Supra", "price": { "amount": 40000.00, "currency": "USD" } }""");
var second = JsonNode.Parse("""{ "model": "Supra", "price": { "amount": 42000.00, "currency": "USD" }, "color": "Red" }""");

foreach (var path in JsonDifferenceFinder.FindDifferences(first, second))
{
    Console.WriteLine(path);
}

static void PrintResult(Dictionary<string, string> result)
{
    foreach (var (key, value) in result)
    {
        Console.WriteLine($"{key}: {value}");
    }
}
