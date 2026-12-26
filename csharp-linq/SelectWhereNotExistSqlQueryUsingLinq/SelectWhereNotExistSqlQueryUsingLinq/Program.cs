using Microsoft.EntityFrameworkCore;
using SelectWhereNotExistSqlQueryUsingLinq;

using var context = new EmployeeDbContext();

if (context.Database.EnsureCreated())
{
    context.AddSeedData();
}

Console.WriteLine(QueryExecutor.EmployeeHasTasks(context, 1));
Console.WriteLine(QueryExecutor.EmployeeHasTasks(context, 4));
Console.WriteLine();

var unassignedEmployees = QueryExecutor.GetUnassignedEmployeesAnyQuerySyntax(context);
Console.WriteLine(unassignedEmployees.ToQueryString());
unassignedEmployees = QueryExecutor.GetUnassignedEmployeesAnyMethodSyntax(context);
Console.WriteLine(unassignedEmployees.ToQueryString());

foreach (var employee in unassignedEmployees)
{
    Console.WriteLine($"Name: {employee.Name}, Id: {employee.Id}");
}

Console.WriteLine();

var queryMethods = new Func<EmployeeDbContext, IQueryable<Employee>>[]
{
    QueryExecutor.GetUnassignedEmployeesJoinQuerySyntax,
    QueryExecutor.GetUnassignedEmployeesJoinMethodSyntax,
    QueryExecutor.GetUnassignedEmployeesContainsQuerySyntax,
    QueryExecutor.GetUnassignedEmployeesContainsMethodSyntax,
    QueryExecutor.GetUnassignedEmployeesAllQuerySyntax,
    QueryExecutor.GetUnassignedEmployeesAllMethodSyntax
};

foreach (var queryMethod in queryMethods)
{
    var employees = queryMethod(context);
    Console.WriteLine(employees.ToQueryString());
    PrintEmployeeDetails(employees.ToList());
    Console.WriteLine();
}

var otherEmployees = QueryExecutor.GetEmployeesNotInList(context, [1, 2]);
Console.WriteLine(otherEmployees.ToQueryString());
PrintEmployeeDetails(otherEmployees.ToList());

static void PrintEmployeeDetails(List<Employee> employees)
{
    foreach (var employee in employees)
    {
        Console.WriteLine($"Name: {employee.Name}, Id: {employee.Id}");
    }
}
