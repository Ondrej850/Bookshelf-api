using BookshelfApi.Data;
using BookshelfApi.DTOs.Books;
using BookshelfApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BookshelfApi.Services;

public class BookService : IBookService
{
    private readonly ApplicationDbContext _db;

    public BookService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<(IEnumerable<BookResponse> Items, int TotalCount)> GetAll(int page, int pageSize)
    {
        var query = _db.Books.OrderByDescending(b => b.CreatedAt);
        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(b => ToResponse(b))
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<BookResponse?> GetById(Guid id)
    {
        var book = await _db.Books.FindAsync(id);
        return book == null ? null : ToResponse(book);
    }

    public async Task<BookResponse> Create(CreateBookRequest request)
    {
        var book = new Book
        {
            Title = request.Title,
            Author = request.Author,
            ISBN = request.ISBN,
            Description = request.Description,
            CoverImageUrl = request.CoverImageUrl,
            PublishedYear = request.PublishedYear,
            Genre = request.Genre
        };

        _db.Books.Add(book);
        await _db.SaveChangesAsync();
        return ToResponse(book);
    }

    public async Task<BookResponse?> Update(Guid id, UpdateBookRequest request)
    {
        var book = await _db.Books.FindAsync(id);
        if (book == null) return null;

        if (request.Title != null) book.Title = request.Title;
        if (request.Author != null) book.Author = request.Author;
        if (request.ISBN != null) book.ISBN = request.ISBN;
        if (request.Description != null) book.Description = request.Description;
        if (request.CoverImageUrl != null) book.CoverImageUrl = request.CoverImageUrl;
        if (request.PublishedYear.HasValue) book.PublishedYear = request.PublishedYear;
        if (request.Genre != null) book.Genre = request.Genre;

        await _db.SaveChangesAsync();
        return ToResponse(book);
    }

    public async Task<bool> Delete(Guid id)
    {
        var book = await _db.Books.FindAsync(id);
        if (book == null) return false;

        _db.Books.Remove(book);
        await _db.SaveChangesAsync();
        return true;
    }

    private static BookResponse ToResponse(Book b) => new()
    {
        Id = b.Id,
        Title = b.Title,
        Author = b.Author,
        ISBN = b.ISBN,
        Description = b.Description,
        CoverImageUrl = b.CoverImageUrl,
        PublishedYear = b.PublishedYear,
        Genre = b.Genre,
        CreatedAt = b.CreatedAt
    };
}
