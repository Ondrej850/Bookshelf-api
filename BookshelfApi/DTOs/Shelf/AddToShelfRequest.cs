using System.ComponentModel.DataAnnotations;
using BookshelfApi.Models;

namespace BookshelfApi.DTOs.Shelf;

public class AddToShelfRequest
{
    [Required]
    public Guid BookId { get; set; }

    public ReadingStatus Status { get; set; } = ReadingStatus.WantToRead;

    [Range(1, 5)]
    public int? Rating { get; set; }

    public string? Notes { get; set; }
}
