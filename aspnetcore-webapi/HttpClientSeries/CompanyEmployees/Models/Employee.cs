using System.ComponentModel.DataAnnotations;

namespace CompanyEmployees.Models;

public class Employee
{
    public Guid Id { get; set; }

    [MaxLength(30)]
    public required string Name { get; set; }

    public int Age { get; set; }

    [MaxLength(20)]
    public required string Position { get; set; }

    public Guid CompanyId { get; set; }
    public Company? Company { get; set; }
}
