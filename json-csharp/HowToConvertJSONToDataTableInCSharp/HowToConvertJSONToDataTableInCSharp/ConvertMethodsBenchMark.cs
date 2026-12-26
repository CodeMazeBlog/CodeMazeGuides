using System.Data;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;

namespace HowToConvertJSONToDataTableInCSharp
{
    [InProcess]
    [MemoryDiagnoser(false)]
    [Orderer(SummaryOrderPolicy.FastestToSlowest)]
    public class ConvertMethodsBenchMark
    {
        private string _sampleJson = string.Empty;

        [GlobalSetup]
        public void Setup()
            => _sampleJson = GenerateBenchmarkStudentJson.Generate10000StudentsJsonData();

        [Benchmark]
        public DataTable? UseNewtonsoftJson() => ConvertMethods.UseNewtonsoftJson(_sampleJson);

        [Benchmark]
        public DataTable? UseSystemTextJson() => ConvertMethods.UseSystemTextJson(_sampleJson);

        [Benchmark]
        public DataTable? ManuallyConvertJsonToDataTable()
            => ConvertMethods.ManuallyConvertJsonToDataTable(_sampleJson);
    }
}