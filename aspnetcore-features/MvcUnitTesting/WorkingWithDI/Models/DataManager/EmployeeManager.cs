using System.Collections.Concurrent;
using WorkingWithDI.Models.Repository;

namespace WorkingWithDI.Models.DataManager;

public class EmployeeManager : IDataRepository<Employee>
{
    // Stands in for a database table, so all requests share it.
    private static readonly ConcurrentQueue<Employee> _employees = new(
    [
        new Employee { Id = 1, Name = "John" },
        new Employee { Id = 2, Name = "Doe" }
    ]);

    public IEnumerable<Employee> GetAll()
    {
        return _employees;
    }

    public void Add(Employee employee)
    {
        _employees.Enqueue(employee);
    }
}
