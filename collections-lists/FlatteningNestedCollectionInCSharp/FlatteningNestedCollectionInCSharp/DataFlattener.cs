using FlatteningNestedCollectionInCSharp.Models;

namespace FlatteningNestedCollectionInCSharp;

public static class DataFlattener
{
    public static List<int> FlattenListOfLists(List<List<int>> listOfLists)
    {
        return listOfLists.SelectMany(list => list).ToList();
    }

    public static List<int> FlattenListOfListsWithQueryExpression(List<List<int>> listOfLists)
    {
        return (from list in listOfLists
                from number in list
                select number).ToList();
    }

    public static IEnumerable<DepartmentFlattened> FlattenWithSelect(Department department)
    {
        return department.Employees.Select(employee =>
            new DepartmentFlattened(
                department.Name,
                employee.Name,
                employee.Email
                )
            );
    }

    public static IEnumerable<DepartmentFlattened> FlattenWithQueryExpression(Department department)
    {
        return from employee in department.Employees
            select new DepartmentFlattened(department.Name, employee.Name, employee.Email);
    }

    public static IEnumerable<DepartmentFlattenedMultipleCollections> FlattenWithSelectMany(Department department)
    {
        return department.Employees.SelectMany(
            employee => (department.Projects ?? []).Select(project => new DepartmentFlattenedMultipleCollections(
                department.Name,
                employee.Name,
                employee.Email,
                project.Title,
                project.Budget
                )
            )
        );
    }

    public static IEnumerable<DepartmentFlattenedComplex> FlattenComplexWithSelectMany(Department department)
    {
        return department.Employees.SelectMany(
            employee => (employee.Certifications ?? []).Select(certification => new DepartmentFlattenedComplex(
                department.Name,
                employee.Name,
                employee.Email,
                certification.Title,
                certification.IssueDate
                )
            )
        );
    }

    public static IEnumerable<OrgUnit> FlattenRecursively(OrgUnit unit)
    {
        return unit.SubUnits
            .SelectMany(FlattenRecursively)
            .Prepend(unit);
    }

    public static IEnumerable<OrgUnit> FlattenWithStack(OrgUnit root)
    {
        var stack = new Stack<OrgUnit>();
        stack.Push(root);

        while (stack.Count > 0)
        {
            var unit = stack.Pop();
            yield return unit;

            foreach (var subUnit in unit.SubUnits.Reverse())
            {
                stack.Push(subUnit);
            }
        }
    }
}
