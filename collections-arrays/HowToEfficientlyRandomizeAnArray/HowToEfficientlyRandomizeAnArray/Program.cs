using BenchmarkDotNet.Running;
using HowToEfficientlyRandomizeAnArray;

PrintOrders("Random.Shuffle", ArrayFunctions.RandomizeWithRandomShuffle);
PrintOrders("LINQ Shuffle", ArrayFunctions.RandomizeWithLinqShuffle);
PrintOrders("OrderBy, Guid", ArrayFunctions.RandomizeWithOrderByAndGuid);
PrintOrders("OrderBy, Random", ArrayFunctions.RandomizeWithOrderByAndRandom);
PrintOrders("Fisher-Yates", ArrayFunctions.RandomizeWithFisherYates);
PrintOrders("Array.Sort", ArrayFunctions.RandomizeWithRandomComparison);

BenchmarkRunner.Run<ArrayBenchmarks>(args: args);

static void PrintOrders(string name, Func<int[], int[]> randomize)
{
    var counts = ArrayFunctions.CountOrders(randomize, 60_000);

    Console.WriteLine($"{name,-15} " +
        string.Join("  ", counts.OrderBy(c => c.Key).Select(c => $"{c.Key}: {c.Value,6}")));
}