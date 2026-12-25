using System.ComponentModel.DataAnnotations;

namespace CompanyEmployees.Models;

public class Company
{
    public Guid Id { get; set; }

    [MaxLength(60)]
    public required string Name { get; set; }

    [MaxLength(60)]
    public required string Address { get; set; }

    public string? Country { get; set; }

    public ICollection<Employee> Employees { get; set; } = [];
}
