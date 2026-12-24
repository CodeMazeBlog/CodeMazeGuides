using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;

namespace GetFirstRecordInEachGroup;

[InProcess]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[HideColumns("Job", "Error", "StdDev", "Median")]
[MemoryDiagnoser(false)]
[RankColumn]
public class PerformanceBenchmark
{
    private List<Student> _students = [];

    [GlobalSetup]
    public void Setup() => _students = Methods.GenerateStudents();

    [Benchmark]
    public List<Student> LinqGroupBy1() =>
        _students.GetYoungestStudentInClassLinqGroupBy1();

    [Benchmark]
    public List<Student> LinqGroupBy2() =>
        _students.GetYoungestStudentInClassLinqGroupBy2();

    [Benchmark]
    public List<Student> LinqMaxBy() =>
        _students.GetYoungestStudentInClassLinqMaxBy();

    [Benchmark]
    public List<Student> LinqDistinctBy() =>
        _students.GetYoungestStudentInClassLinqDistinctBy();

    [Benchmark]
    public List<Student> LinqLookup() =>
        _students.GetYoungestStudentInClassLinqLookup();

    [Benchmark]
    public List<Student> LinqDictionary() =>
        _students.GetYoungestStudentInClassLinqDictionary();

    [Benchmark]
    public List<Student> LinqAggregateBy() =>
        _students.GetYoungestStudentInClassLinqAggregateBy();

    [Benchmark]
    public List<Student> IterativeDictionary() =>
        _students.GetYoungestStudentInClassIterativeDictionary();
}
