using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;

namespace RemoveHtmlTagsFromString;

[InProcess]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[MemoryDiagnoser]
public class RemoveHtmlTagBenchmark
{
    private string HTML_TEXT = string.Empty;

    [GlobalSetup]
    public void Setup()
    {
        HTML_TEXT = File.ReadAllText("./long.html");
    }

    [Benchmark(Description = "UseRegularExpression")]
    public string Benchmark_UseRegularExpression() => HtmlTagRemover.UseRegularExpression(HTML_TEXT);

    [Benchmark(Description = "UseGeneratedRegex")]
    public string Benchmark_UseGeneratedRegex() => HtmlTagRemover.UseGeneratedRegex(HTML_TEXT);

    [Benchmark(Description = "UseHtmlDecode")]
    public string Benchmark_UseHtmlDecode() => HtmlTagRemover.UseHtmlDecode(HTML_TEXT);

    [Benchmark(Description = "UseHtmlAgilityPack")]
    public string Benchmark_UseHtmlAgilityPack() => HtmlTagRemover.UseHtmlAgilityPack(HTML_TEXT);

    [Benchmark(Description = "UseAngleSharp")]
    public string Benchmark_UseAngleSharp() => HtmlTagRemover.UseAngleSharp(HTML_TEXT);

    [Benchmark(Description = "UseXmlXElement")]
    public string Benchmark_UseXmlXElement() => HtmlTagRemover.UseXmlXElement(HTML_TEXT);
}
