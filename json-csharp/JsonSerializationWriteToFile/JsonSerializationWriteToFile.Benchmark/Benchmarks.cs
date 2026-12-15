using System.Text.Json;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Order;
using SystemTextJson = JsonSerializationWriteToFile.Native.JsonFileUtils;
using NewtonsoftJson = JsonSerializationWriteToFile.Newtonsoft.JsonFileUtils;

namespace JsonSerializationWriteToFile.Benchmark;

[InProcess]
[MemoryDiagnoser]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
public class Benchmarks
{
    private List<College> _colleges = null!;
    private string _folder = null!;

    [GlobalSetup]
    public void Setup()
    {
        _colleges = SurveyReport.GetColleges(500, 25, 3).ToList();
        _folder = Path.Combine(Path.GetTempPath(), "JsonWriteBenchmarks");
        Directory.CreateDirectory(_folder);
    }

    [GlobalCleanup]
    public void Cleanup() => Directory.Delete(_folder, recursive: true);

    private string PathOf(string fileName) => Path.Combine(_folder, fileName);

    [BenchmarkCategory(nameof(SystemTextJson))]
    [Benchmark(Baseline = true)]
    public void SimpleWrite() => SystemTextJson.SimpleWrite(_colleges, PathOf("simple.json"));

    [BenchmarkCategory(nameof(SystemTextJson))]
    [Benchmark]
    public void PrettyWrite() => SystemTextJson.PrettyWrite(_colleges, PathOf("pretty.json"));

    [BenchmarkCategory(nameof(SystemTextJson))]
    [Benchmark]
    public void Utf8BytesWrite() => SystemTextJson.Utf8BytesWrite(_colleges, PathOf("utf8bytes.json"));

    [BenchmarkCategory(nameof(SystemTextJson))]
    [Benchmark]
    public void StreamWrite() => SystemTextJson.StreamWrite(_colleges, PathOf("stream.json"));

    [BenchmarkCategory(nameof(SystemTextJson))]
    [Benchmark]
    public Task StreamWriteAsync() => SystemTextJson.StreamWriteAsync(_colleges, PathOf("stream-async.json"));

    // Not a JsonFileUtils method: shows what wrapping the FileStream in our own Utf8JsonWriter costs.
    [BenchmarkCategory(nameof(SystemTextJson))]
    [Benchmark]
    public void StreamWriteViaUtf8JsonWriter()
    {
        using var fileStream = File.Create(PathOf("stream-writer.json"));
        using var utf8JsonWriter = new Utf8JsonWriter(fileStream);

        JsonSerializer.Serialize<object>(utf8JsonWriter, _colleges);
    }

    [BenchmarkCategory(nameof(NewtonsoftJson))]
    [Benchmark(Baseline = true)]
    public void NewtonsoftSimpleWrite() => NewtonsoftJson.SimpleWrite(_colleges, PathOf("newton-simple.json"));

    [BenchmarkCategory(nameof(NewtonsoftJson))]
    [Benchmark]
    public void NewtonsoftPrettyWrite() => NewtonsoftJson.PrettyWrite(_colleges, PathOf("newton-pretty.json"));

    [BenchmarkCategory(nameof(NewtonsoftJson))]
    [Benchmark]
    public void NewtonsoftUtf8BytesWrite() => NewtonsoftJson.Utf8BytesWrite(_colleges, PathOf("newton-utf8bytes.json"));

    [BenchmarkCategory(nameof(NewtonsoftJson))]
    [Benchmark]
    public void NewtonsoftStreamWrite() => NewtonsoftJson.StreamWrite(_colleges, PathOf("newton-stream.json"));
}
