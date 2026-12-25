using System.ComponentModel.DataAnnotations;

namespace WorkingWithDI.Models;

public class Book
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Book Title")]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Genre { get; set; } = string.Empty;

    [DataType(DataType.Currency)]
    [Range(1, 100)]
    public decimal Price { get; set; }

    [Display(Name = "Publish Date")]
    [DataType(DataType.Date)]
    public DateTime PublishDate { get; set; }
}
