using BenchmarkDotNet.Attributes;

namespace HowToCheckIfURLIsValid;

[InProcess]
[MemoryDiagnoser]
[CsvExporter]
[MarkdownExporterAttribute.Default]
[MarkdownExporterAttribute.GitHub]
public class Benchmarks
{
    public const string Url = "https://site.company/?q=search";

    [Benchmark]
    public bool RegexUrlValidationBenchmark()
    {
        return UrlValidator.ValidateUrlWithRegex(Url);
    }
    
    [Benchmark]
    public bool UriCreateValidationBenchmark()
    {
        return UrlValidator.ValidateUrlWithUriCreate(Url, out _);
    }
    
    [Benchmark]
    public bool WebUrlUriCreateValidationBenchmark()
    {
        return UrlValidator.ValidateWebUrlWithUriCreate(Url);
    }
    
    [Benchmark]
    public bool UriWellFormedStringValidationBenchmark()
    {
        return UrlValidator.ValidateUrlWithUriWellFormedString(Url);
    }
}