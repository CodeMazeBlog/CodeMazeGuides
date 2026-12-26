public class Employee(string firstName, string lastName, string address, int employeeId)
    : Person(firstName, lastName, address)
{
    public string EmployeeIdentifier => string.Join(" ", FirstName, LastName, employeeId);
}
