namespace SelectWhereNotExistSqlQueryUsingLinq;

public static class QueryExecutor
{
    public static bool EmployeeHasTasks(EmployeeDbContext context, int employeeId)
    {
        return context.Tasks.Any(task => task.EmployeeId == employeeId);
    }

    public static IQueryable<Employee> GetUnassignedEmployeesAnyQuerySyntax(EmployeeDbContext context)
    {
        var employees =
            from employee in context.Employees
            where !context.Tasks.Any(task => task.EmployeeId == employee.Id)
            select employee;

        return employees;
    }

    public static IQueryable<Employee> GetUnassignedEmployeesAnyMethodSyntax(EmployeeDbContext context)
    {
        var employees = context.Employees
            .Where(employee => !context.Tasks
                .Any(task => task.EmployeeId == employee.Id));

        return employees;
    }

    public static IQueryable<Employee> GetUnassignedEmployeesJoinQuerySyntax(EmployeeDbContext context)
    {
        var employees =
            from employee in context.Employees
            join task in context.Tasks on
            employee.Id equals task.EmployeeId
            into employeeTasks
            from task in employeeTasks.DefaultIfEmpty()
            where task == null
            select employee;

        return employees;
    }

    public static IQueryable<Employee> GetUnassignedEmployeesJoinMethodSyntax(EmployeeDbContext context)
    {
        var employees = context.Employees
            .LeftJoin(
                context.Tasks,
                employee => employee.Id,
                task => task.EmployeeId,
                (employee, task) => new { employee, task })
            .Where(x => x.task == null)
            .Select(x => x.employee);

        return employees;
    }

    public static IQueryable<Employee> GetUnassignedEmployeesContainsQuerySyntax(EmployeeDbContext context)
    {
        var employees =
            from employee in context.Employees
            where !(from task in context.Tasks select task.EmployeeId).Contains(employee.Id)
            select employee;

        return employees;
    }

    public static IQueryable<Employee> GetUnassignedEmployeesContainsMethodSyntax(EmployeeDbContext context)
    {
        var employees = context
            .Employees
            .Where(employee => !context
                .Tasks
                .Select(task => task.EmployeeId)
                .Contains(employee.Id));

        return employees;
    }

    public static IQueryable<Employee> GetEmployeesNotInList(EmployeeDbContext context, List<int> excludedIds)
    {
        var employees = context.Employees
            .Where(employee => !excludedIds.Contains(employee.Id));

        return employees;
    }

    public static IQueryable<Employee> GetUnassignedEmployeesAllQuerySyntax(EmployeeDbContext context)
    {
        var employees =
            from employee in context.Employees
            where context.Tasks.All(task => task.EmployeeId != employee.Id)
            select employee;

        return employees;
    }

    public static IQueryable<Employee> GetUnassignedEmployeesAllMethodSyntax(EmployeeDbContext context)
    {
        var employees = context
            .Employees
            .Where(employee => context.Tasks
                .All(task => task.EmployeeId != employee.Id));

        return employees;
    }
}
