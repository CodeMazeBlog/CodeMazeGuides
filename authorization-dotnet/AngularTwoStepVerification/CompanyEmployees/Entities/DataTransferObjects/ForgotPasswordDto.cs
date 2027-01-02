using System.ComponentModel.DataAnnotations;

namespace CompanyEmployees.Entities.DataTransferObjects;

public class ForgotPasswordDto
{
    [Required]
    [EmailAddress]
    public string? Email { get; set; }
}
