using BenchmarkDotNet.Running;
using GetFirstRecordInEachGroup;
using Microsoft.EntityFrameworkCore;

if (args is ["benchmark"])
{
    BenchmarkRunner.Run<PerformanceBenchmark>();
    return;
}

var students = Methods.GetSampleStudents();

foreach (var student in students.GetYoungestStudentInClassLinqMaxBy())
{
    Console.WriteLine($"Class {student.Class}: {student.FirstName} {student.LastName}");
}

Console.WriteLine();

using var context = new SchoolContext();
context.Database.OpenConnection();
context.Database.EnsureCreated();
context.Students.AddRange(students);
context.SaveChanges();

var query = context.Students
    .GroupBy(m => m.Class)
    .Select(g => g.OrderByDescending(e => e.DateOfBirth).ThenBy(e => e.Id).First());

Console.WriteLine(query.ToQueryString());

Console.WriteLine();

foreach (var student in query)
{
    Console.WriteLine($"Class {student.Class}: {student.FirstName} {student.LastName}");
}
