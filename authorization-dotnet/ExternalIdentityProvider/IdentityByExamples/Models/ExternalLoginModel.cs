using System.ComponentModel.DataAnnotations;

namespace IdentityByExamples.Models;

public class ExternalLoginModel
{
    public string? Email { get; set; }

    public bool AccountExists { get; set; }

    [DataType(DataType.Password)]
    public string? Password { get; set; }
}
