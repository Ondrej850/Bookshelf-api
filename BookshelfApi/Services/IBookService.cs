using BookshelfApi.DTOs.Books;

namespace BookshelfApi.Services;

public interface IBookService
{
    Task<(IEnumerable<BookResponse> Items, int TotalCount)> GetAll(int page, int pageSize);
    Task<BookResponse?> GetById(Guid id);
    Task<BookResponse> Create(CreateBookRequest request);
    Task<BookResponse?> Update(Guid id, UpdateBookRequest request);
    Task<bool> Delete(Guid id);
}
