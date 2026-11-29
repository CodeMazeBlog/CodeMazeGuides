var capitals = new Dictionary<string, string>()
{
    {"Turkey", "Ankara"},
    {"UK", "London"},
    {"USA", "Washington"}
};

var element = capitals.ElementAt(2);

Console.WriteLine(element);

Console.WriteLine($"Just Key: {capitals.ElementAt(2).Key}");

Console.WriteLine($"Just Value: {capitals.ElementAt(2).Value}");

var outOfRange = capitals.ElementAtOrDefault(5);

Console.WriteLine($"Out of range: {outOfRange}");

var pairs = capitals.ToArray();

for (var i = 0; i < pairs.Length; i++)
{
    Console.WriteLine($"{i}: {pairs[i].Key}");
}

Console.WriteLine($"This is the indexer access of the UK capital: {capitals["UK"]}");

capitals.Remove("Turkey");
capitals.Add("Germany", "Berlin");

Console.WriteLine($"Index 0 after Remove and Add: {capitals.ElementAt(0)}");

var orderedCapitals = new OrderedDictionary<string, string>()
{
    {"Turkey", "Ankara"},
    {"UK", "London"},
    {"USA", "Washington"}
};

Console.WriteLine(orderedCapitals.GetAt(2));

orderedCapitals.Remove("Turkey");
orderedCapitals.Add("Germany", "Berlin");

Console.WriteLine($"Index 0 after Remove and Add: {orderedCapitals.GetAt(0)}");

Console.WriteLine($"Index of USA: {orderedCapitals.IndexOf("USA")}");
