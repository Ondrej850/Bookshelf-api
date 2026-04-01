using BookshelfApi.Data;
using BookshelfApi.DTOs.Shelf;
using BookshelfApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BookshelfApi.Services;

public class ShelfService : IShelfService
{
    private readonly ApplicationDbContext _db;

    public ShelfService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IEnumerable<UserBookResponse>> GetShelf(Guid userId)
    {
        return await _db.UserBooks
            .Where(ub => ub.UserId == userId)
            .Include(ub => ub.Book)
            .OrderByDescending(ub => ub.CreatedAt)
            .Select(ub => ToResponse(ub))
            .ToListAsync();
    }

    public async Task<UserBookResponse> AddToShelf(Guid userId, AddToShelfRequest request)
    {
        if (await _db.UserBooks.AnyAsync(ub => ub.UserId == userId && ub.BookId == request.BookId))
            throw new InvalidOperationException("Book is already on your shelf.");

        if (!await _db.Books.AnyAsync(b => b.Id == request.BookId))
            throw new KeyNotFoundException("Book not found.");

        var userBook = new UserBook
        {
            UserId = userId,
            BookId = request.BookId,
            Status = request.Status,
            Rating = request.Rating,
            Notes = request.Notes
        };

        _db.UserBooks.Add(userBook);
        await _db.SaveChangesAsync();

        await _db.Entry(userBook).Reference(ub => ub.Book).LoadAsync();
        return ToResponse(userBook);
    }

    public async Task<UserBookResponse?> UpdateOnShelf(Guid userId, Guid bookId, UpdateShelfRequest request)
    {
        var userBook = await _db.UserBooks
            .Include(ub => ub.Book)
            .FirstOrDefaultAsync(ub => ub.UserId == userId && ub.BookId == bookId);

        if (userBook == null) return null;

        if (request.Status.HasValue) userBook.Status = request.Status.Value;
        if (request.Rating.HasValue) userBook.Rating = request.Rating;
        if (request.Notes != null) userBook.Notes = request.Notes;
        if (request.StartedAt.HasValue) userBook.StartedAt = request.StartedAt;
        if (request.FinishedAt.HasValue) userBook.FinishedAt = request.FinishedAt;

        await _db.SaveChangesAsync();
        return ToResponse(userBook);
    }

    public async Task<bool> RemoveFromShelf(Guid userId, Guid bookId)
    {
        var userBook = await _db.UserBooks
            .FirstOrDefaultAsync(ub => ub.UserId == userId && ub.BookId == bookId);

        if (userBook == null) return false;

        _db.UserBooks.Remove(userBook);
        await _db.SaveChangesAsync();
        return true;
    }

    private static UserBookResponse ToResponse(UserBook ub) => new()
    {
        BookId = ub.BookId,
        Title = ub.Book.Title,
        Author = ub.Book.Author,
        CoverImageUrl = ub.Book.CoverImageUrl,
        Status = ub.Status,
        Rating = ub.Rating,
        Notes = ub.Notes,
        StartedAt = ub.StartedAt,
        FinishedAt = ub.FinishedAt,
        AddedAt = ub.CreatedAt
    };
}
