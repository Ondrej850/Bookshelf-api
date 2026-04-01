namespace BookshelfApi.DTOs.Books;

public class UpdateBookRequest
{
    public string? Title { get; set; }
    public string? Author { get; set; }
    public string? ISBN { get; set; }
    public string? Description { get; set; }
    public string? CoverImageUrl { get; set; }
    public int? PublishedYear { get; set; }
    public string? Genre { get; set; }
}
