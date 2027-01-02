using System.Text;
using BenchmarkDotNet.Attributes;

namespace BenchmarkRunner;

[InProcess]
[MemoryDiagnoser]
public class StringBuilderBenchmark
{
    private const string Characters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

    private string _letters = string.Empty;

    [GlobalSetup]
    public void Setup()
    {
        var random = new Random(42);

        _letters = new string(random.GetItems<char>(Characters, 2000));
    }

    [Benchmark]
    public string AppendWithStringBuilder()
    {
        var stringBuilder = new StringBuilder("1234");

        for (var i = 0; i < 1000; i++)
        {
            stringBuilder.Append(i);
        }

        return stringBuilder.ToString();
    }

    [Benchmark]
    public string AppendWithString()
    {
        var text = "1234";

        for (var i = 0; i < 1000; i++)
        {
            text += i;
        }

        return text;
    }

    [Benchmark]
    public string InsertWithStringBuilder()
    {
        var stringBuilder = new StringBuilder("0");

        for (var i = 0; i < 1000; i++)
        {
            stringBuilder.Insert(0, "0");
        }

        return stringBuilder.ToString();
    }

    [Benchmark]
    public string InsertWithString()
    {
        var text = "0";

        for (var i = 0; i < 1000; i++)
        {
            text = text.Insert(0, "0");
        }

        return text;
    }

    [Benchmark]
    public string RemoveWithStringBuilder()
    {
        var stringBuilder = new StringBuilder(_letters);

        for (var i = 0; i < 100; i++)
        {
            stringBuilder.Remove(1, 2);
        }

        return stringBuilder.ToString();
    }

    [Benchmark]
    public string RemoveWithString()
    {
        var text = _letters;

        for (var i = 0; i < 100; i++)
        {
            text = text.Remove(1, 2);
        }

        return text;
    }

    [Benchmark]
    public string ReplaceWithStringBuilder()
    {
        var stringBuilder = new StringBuilder(_letters);

        foreach (var character in Characters)
        {
            stringBuilder.Replace(character, '0');
        }

        return stringBuilder.ToString();
    }

    [Benchmark]
    public string ReplaceWithString()
    {
        var text = _letters;

        foreach (var character in Characters)
        {
            text = text.Replace(character, '0');
        }

        return text;
    }
}
