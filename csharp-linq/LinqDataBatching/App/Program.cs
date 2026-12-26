using App;

// Run the BenchmarkDotNet benchmarks only when asked: dotnet run -c Release -- benchmark
if (args.Contains("benchmark"))
{
    DataBatchingBenchmarks.RunBenchmarks();
    return;
}

// Split a short list with the built-in method
var numbers = Enumerable.Range(1, 10).ToList();

foreach (var batch in numbers.Chunk(4))
{
    Console.WriteLine(string.Join(", ", batch));
}

// Create a list of integers
var data = Enumerable.Range(0, 10000).ToList();

// Call each of the batching methods
var traditionalBatches = data.BatchByTraditional(100);
var linqBatches = data.BatchByLinq(100);
var chunkBatches = data.BatchByChunk(100);

// Print the batches by each method
Console.WriteLine("Traditional method batches:");
foreach (var batch in traditionalBatches)
{
    Console.WriteLine(string.Join(", ", batch));
}

Console.WriteLine("LINQ method batches:");
foreach (var batch in linqBatches)
{
    Console.WriteLine(string.Join(", ", batch));
}

Console.WriteLine("Chunk method batches:");
foreach (var batch in chunkBatches)
{
    Console.WriteLine(string.Join(", ", batch));
}

// Print the number of batches created by each method
Console.WriteLine($"Traditional method created {traditionalBatches.Count} batches");
Console.WriteLine($"LINQ method created {linqBatches.Count} batches");
Console.WriteLine($"Chunk method created {chunkBatches.Count()} batches");

// Chunk() reads the source only when we iterate over the result
var source = new List<int> { 1, 2, 3, 4 };
var chunks = source.Chunk(2);
source.Add(5);

Console.WriteLine($"Chunk() created {chunks.Count()} batches");