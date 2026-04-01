namespace BookshelfApi.DTOs.Books;

public class BookResponse
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string? ISBN { get; set; }
    public string? Description { get; set; }
    public string? CoverImageUrl { get; set; }
    public int? PublishedYear { get; set; }
    public string? Genre { get; set; }
    public DateTime CreatedAt { get; set; }
}
