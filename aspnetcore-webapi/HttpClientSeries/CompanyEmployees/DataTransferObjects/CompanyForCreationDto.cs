using System.ComponentModel.DataAnnotations;

namespace CompanyEmployees.DataTransferObjects;

public class CompanyForCreationDto
{
    [Required, MaxLength(60)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(60)]
    public string Address { get; set; } = string.Empty;

    public string? Country { get; set; }
}
