using System.ComponentModel.DataAnnotations;

namespace BookshelfApi.DTOs.Books;

public class CreateBookRequest
{
    [Required]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Author { get; set; } = string.Empty;

    public string? ISBN { get; set; }
    public string? Description { get; set; }
    public string? CoverImageUrl { get; set; }
    public int? PublishedYear { get; set; }
    public string? Genre { get; set; }
}
