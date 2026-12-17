using AppendValuesToQueryString;
using BenchmarkDotNet.Attributes;

namespace AppendValuesToQueryStringBenchmark
{
    [InProcess]
    public class ToQueryStringBenchmark
    {
        private readonly string url = "https://test.com/Books?author=rowling&language=english#section1";

        private readonly Dictionary<string, string> queryParams = new()
        {
            {"genre", "science fiction" },
            {"author", "james martin" }
        };

        private readonly Dictionary<string, string?> appendParams = new()
        {
            {"genre", "science fiction" }
        };

        [Benchmark]
        public string ModifyQueryStringUsingParseQueryString() =>
            QueryStringHelper.CreateURLUsingParseQueryString(url, queryParams);

        [Benchmark]
        public string ModifyQueryStringUsingParseQuery() =>
            QueryStringHelper.CreateURLUsingParseQuery(url, queryParams);

        [Benchmark]
        public string AppendQueryStringUsingAddQueryString() =>
            QueryStringHelper.CreateURLUsingAddQueryString(url, appendParams);

        [Benchmark]
        public string ModifyQueryStringManually() =>
            QueryStringHelper.CreateURL(url, queryParams);
    }
}
