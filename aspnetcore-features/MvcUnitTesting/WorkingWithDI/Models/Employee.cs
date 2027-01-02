using System.ComponentModel.DataAnnotations;

namespace WorkingWithDI.Models;

public class Employee
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;
}
