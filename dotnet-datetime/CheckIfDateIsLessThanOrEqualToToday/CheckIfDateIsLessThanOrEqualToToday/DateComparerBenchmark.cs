using System.Globalization;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;

namespace CheckIfDateIsLessThanOrEqualToToday;

[InProcess]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
public class DateComparerBenchmark
{
    private DateComparer _dateComparer = null!;

    [GlobalSetup]
    public void Setup() =>
        _dateComparer = new DateComparer(
            DateTime.Today.ToString("MM/dd/yyyy", CultureInfo.InvariantCulture));

    [Benchmark]
    public bool CheckWithComparisonOperator() =>
        _dateComparer.CheckWithComparisonOperator();

    [Benchmark]
    public bool CheckWithCompareTo() =>
        _dateComparer.CheckWithCompareTo();

    [Benchmark]
    public bool CheckWithDayNumber() =>
        _dateComparer.CheckWithDayNumber();

    [Benchmark]
    public bool CheckWithTimeSpan() =>
        _dateComparer.CheckWithTimeSpan();

    [Benchmark]
    public bool CheckWithFreshToday() =>
        _dateComparer.CheckWithFreshToday();
}