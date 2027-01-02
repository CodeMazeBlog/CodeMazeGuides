using System.ComponentModel.DataAnnotations;

namespace BookStore.Models;

public class Book
{
    public int Id { get; set; }

    [Display(Name = "Book Title")]
    [Required]
    [StringLength(maximumLength: 50, ErrorMessage = "The Title length should be between 2 and 50.", MinimumLength = 2)]
    public string Title { get; set; } = string.Empty;

    public string? Genre { get; set; }

    public List<string> Authors { get; set; } = [];

    [DataType(DataType.Currency)]
    [Range(1, 100)]
    public decimal Price { get; set; }

    [Display(Name = "Publish Date")]
    [DataType(DataType.Date)]
    public DateTime PublishDate { get; set; }
}
