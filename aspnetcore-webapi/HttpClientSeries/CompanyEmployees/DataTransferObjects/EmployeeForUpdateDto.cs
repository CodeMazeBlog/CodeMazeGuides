using System.ComponentModel.DataAnnotations;

namespace CompanyEmployees.DataTransferObjects;

public class EmployeeForUpdateDto
{
    [Required, MaxLength(30)]
    public string Name { get; set; } = string.Empty;

    public int Age { get; set; }

    [Required, MaxLength(20)]
    public string Position { get; set; } = string.Empty;
}
