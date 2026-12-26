using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using SystemTextJson = JsonToXmlBackAndForth.Native.NativeJsonXmlUtils;
using NewtonsoftJson = JsonToXmlBackAndForth.Newtonsoft.JsonXmlUtils;

namespace JsonToXmlBackAndForth.Benchmark
{
    [Orderer(SummaryOrderPolicy.FastestToSlowest)]
    [InProcess]
    [CategoriesColumn]
    [GroupBenchmarksBy(BenchmarkDotNet.Configs.BenchmarkLogicalGroupRule.ByCategory)]
    public class Benchmarks
    {
        private static readonly string _json = MovieStats.Json;
        private static readonly string _xml = MovieStats.Xml;

        [BenchmarkCategory("JSON to XML")]
        [Benchmark(Baseline = true)]
        public string SystemTextJsonToXml()
        {
            return SystemTextJson.JsonToXml(_json);
        }

        [BenchmarkCategory("JSON to XML")]
        [Benchmark]
        public string NewtonsoftJsonToXml()
        {
            return NewtonsoftJson.JsonToXml(_json);
        }

        [BenchmarkCategory("XML to JSON")]
        [Benchmark(Baseline = true)]
        public string SystemTextXmlToJson()
        {
            return SystemTextJson.XmlToJson(_xml);
        }

        [BenchmarkCategory("XML to JSON")]
        [Benchmark]
        public string NewtonsoftXmlToJson()
        {
            return NewtonsoftJson.XmlToJson(_xml);
        }
    }
}