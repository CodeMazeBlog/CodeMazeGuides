using System.ComponentModel.DataAnnotations;

namespace MvcFilters.Models;

public class Book
{
    public long Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;
}
