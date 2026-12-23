using BenchmarkDotNet.Running;
using DataTableToJsonTest;
using DataTableToJsonTests;
using System.Data;

if (args.Contains("benchmark"))
{
    BenchmarkRunner.Run<Benchmark>();
    return;
}

var students = new DataTable();
students.Columns.Add("FirstName", typeof(string));
students.Columns.Add("LastName", typeof(string));
students.Columns.Add("BirthYear", typeof(int));

students.Rows.Add("Ana", "Reed", 1998);
students.Rows.Add("Sam \"Ace\"", "Stone", DBNull.Value);

Console.WriteLine(Methods.DataTableNewtonsoftJsonNet(students));
Console.WriteLine(Methods.DataTableSystemTextJson(students));
Console.WriteLine(Methods.DataTableStringBuilder(students));
Console.WriteLine(Methods.DataTableLinq(students));
