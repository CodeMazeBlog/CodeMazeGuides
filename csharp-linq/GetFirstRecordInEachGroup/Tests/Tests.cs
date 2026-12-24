using GetFirstRecordInEachGroup;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace Tests;

public class Tests
{
    private static readonly List<Student> _students = Methods.GenerateStudents();
    private readonly Dictionary<int, Student> _groupedStudents = new();

    public Tests()
    {
        foreach (var student in _students)
        {
            if (!_groupedStudents.TryAdd(student.Class, student) &&
                student.DateOfBirth > _groupedStudents[student.Class].DateOfBirth)
                _groupedStudents[student.Class] = student;
        }
    }

    // Every method returns the instances of the source list, so we compare references.
    private void ValidateResults(List<Student> students)
    {
        Assert.Equal(_groupedStudents.Count, students.Count);
        Assert.All(students, student => Assert.Same(_groupedStudents[student.Class], student));
    }

    [Fact]
    public void WhenLinqGroupBy1_ThenSuccess()
        => ValidateResults(_students.GetYoungestStudentInClassLinqGroupBy1());

    [Fact]
    public void WhenLinqGroupBy2_ThenSuccess()
        => ValidateResults(_students.GetYoungestStudentInClassLinqGroupBy2());

    [Fact]
    public void WhenLinqMaxBy_ThenSuccess()
        => ValidateResults(_students.GetYoungestStudentInClassLinqMaxBy());

    [Fact]
    public void WhenLinqDistinctBy_ThenSuccess()
        => ValidateResults(_students.GetYoungestStudentInClassLinqDistinctBy());

    [Fact]
    public void WhenLinqLookup_ThenSuccess()
        => ValidateResults(_students.GetYoungestStudentInClassLinqLookup());

    [Fact]
    public void WhenLinqDictionary_ThenSuccess()
        => ValidateResults(_students.GetYoungestStudentInClassLinqDictionary());

    [Fact]
    public void WhenLinqAggregateBy_ThenSuccess()
        => ValidateResults(_students.GetYoungestStudentInClassLinqAggregateBy());

    [Fact]
    public void WhenIterativeDictionary_ThenSuccess()
        => ValidateResults(_students.GetYoungestStudentInClassIterativeDictionary());

    [Fact]
    public void WhenDistinctByWithoutOrdering_ThenKeepsFirstInListOrder()
        => Assert.Equal(["Emma", "Liam"], Methods.GetSampleStudents()
            .GetFirstStudentInClassLinqDistinctBy().Select(m => m.FirstName));

    public static TheoryData<Func<List<Student>, List<Student>>> YoungestStudentMethods =>
    [
        Methods.GetYoungestStudentInClassLinqGroupBy1,
        Methods.GetYoungestStudentInClassLinqGroupBy2,
        Methods.GetYoungestStudentInClassLinqMaxBy,
        Methods.GetYoungestStudentInClassLinqDistinctBy,
        Methods.GetYoungestStudentInClassLinqLookup,
        Methods.GetYoungestStudentInClassLinqDictionary,
        Methods.GetYoungestStudentInClassLinqAggregateBy,
        Methods.GetYoungestStudentInClassIterativeDictionary
    ];

    [Theory]
    [MemberData(nameof(YoungestStudentMethods), DisableDiscoveryEnumeration = true)]
    public void WhenTie_ThenKeepsFirstInListOrder(Func<List<Student>, List<Student>> method)
        => Assert.Equal(["Noah", "Olivia"], method(Methods.GetSampleStudents())
            .OrderBy(m => m.Class).Select(m => m.FirstName));

    [Fact]
    public void WhenTieBreaker_ThenLastNameDecides()
        => Assert.Equal(["Olivia", "Mia"], Methods.GetSampleStudents()
            .GetYoungestStudentInClassWithTieBreaker().Select(m => m.FirstName));

    [Fact]
    public void WhenGroupByToDictionary_ThenKeyFindsYoungestStudent()
        => Assert.Same(_groupedStudents[1], _students.GetYoungestStudentByClass()[1]);

    [Fact]
    public void WhenBenchmarkMethodsRun_ThenEachReturnsOneStudentPerClass()
    {
        var benchmark = new PerformanceBenchmark();
        benchmark.Setup();

        Assert.Equal(_groupedStudents.Count, benchmark.LinqMaxBy().Count);
        Assert.Equal(_groupedStudents.Count, benchmark.IterativeDictionary().Count);
    }

    [Fact]
    public void WhenEFCore_ThenGroupByFirstRunsAsRowNumber()
    {
        using var context = CreateContext();

        var query = context.Students
            .GroupBy(m => m.Class)
            .Select(g => g.OrderByDescending(e => e.DateOfBirth).ThenBy(e => e.Id).First());
        var names = query.AsEnumerable().OrderBy(m => m.Class).Select(m => m.FirstName);

        Assert.Contains("ROW_NUMBER() OVER(PARTITION BY", query.ToQueryString());
        Assert.Equal(["Noah", "Olivia"], names);
    }

    [Fact]
    public void WhenEFCoreDistinctBy_ThenThrows()
    {
        using var context = CreateContext();

        Assert.Throws<InvalidOperationException>(() => context.Students.DistinctBy(m => m.Class).ToList());
    }

    private static SchoolContext CreateContext()
    {
        var context = new SchoolContext();
        context.Database.OpenConnection();
        context.Database.EnsureCreated();
        context.Students.AddRange(Methods.GetSampleStudents());
        context.SaveChanges();

        return context;
    }
}
