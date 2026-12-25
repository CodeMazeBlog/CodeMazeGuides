using BenchmarkDotNet.Running;
using CompareTwoDictionaries;

Dictionary<int, string> dict1
    = new()
    {
        {1, "Rosary Ogechi"},
        {2, "Clare Chiamaka"},
    };

Dictionary<int, string> dict2
    = new()
    {
        {1, "Rosary Ogechi"},
        {2, "Clare Chiamaka"},
    };

Console.WriteLine($"dict1 == dict2: {dict1 == dict2}");
Console.WriteLine($"dict1.Equals(dict2): {dict1.Equals(dict2)}");

Console.WriteLine($"UseForeachLoop: {DictionaryEqualityComparer.UseForeachLoop(dict1, dict2)}");
Console.WriteLine($"UseSequenceEqual: {DictionaryEqualityComparer.UseSequenceEqual(dict1, dict2)}");
Console.WriteLine($"UseEnumerableAll: {DictionaryEqualityComparer.UseEnumerableAll(dict1, dict2)}");

Dictionary<string, int> caseSensitive = new() { { "apple", 1 } };
Dictionary<string, int> ignoreCase = new(StringComparer.OrdinalIgnoreCase) { { "APPLE", 1 } };

Console.WriteLine($"caseSensitive vs ignoreCase: {DictionaryEqualityComparer.UseForeachLoop(caseSensitive, ignoreCase)}");
Console.WriteLine($"ignoreCase vs caseSensitive: {DictionaryEqualityComparer.UseForeachLoop(ignoreCase, caseSensitive)}");

BenchmarkRunner.Run<DictionaryEqualityComparerBenchmark>();