using System.ComponentModel.DataAnnotations;
using BookshelfApi.Models;

namespace BookshelfApi.DTOs.Shelf;

public class UpdateShelfRequest
{
    public ReadingStatus? Status { get; set; }

    [Range(1, 5)]
    public int? Rating { get; set; }

    public string? Notes { get; set; }
    public DateTime? StartedAt { get; set; }
    public DateTime? FinishedAt { get; set; }
}
