using BenchmarkDotNet.Attributes;
using DeserializeComplexJSONObject;
using DeserializeComplexJSONObject.POCO;

namespace BenchmarkRunner
{
    [InProcess]
    public class DeserializerBenchmark
    {
        private readonly MicrosoftDeserializer _microsoftDeserializer = new();
        private readonly NewtonsoftDeserializer _newtonsoftDeserializer = new();

        private string _veryBigJson = string.Empty;

        [GlobalSetup]
        public void Setup() => _veryBigJson = ReadJsonFile();

        private static string ReadJsonFile()
        {
            using StreamReader reader = new(Path.Combine(AppContext.BaseDirectory, "JsonFiles", "VeryBigJson.json"));
            return reader.ReadToEnd();
        }

        [Benchmark]
        public Company? DeserializeUsingGenericSystemTextJson()
            => _microsoftDeserializer.DeserializeUsingGenericSystemTextJson(_veryBigJson);

        [Benchmark]
        public Company? DeserializeUsingSystemTextJson()
            => _microsoftDeserializer.DeserializeUsingSystemTextJson(_veryBigJson);

        [Benchmark]
        public Company? DeserializeUsingGenericNewtonsoftJson()
            => _newtonsoftDeserializer.DeserializeUsingGenericNewtonsoftJson(_veryBigJson);
    }
}