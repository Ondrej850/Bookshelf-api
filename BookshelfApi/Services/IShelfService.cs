using BookshelfApi.DTOs.Shelf;

namespace BookshelfApi.Services;

public interface IShelfService
{
    Task<IEnumerable<UserBookResponse>> GetShelf(Guid userId);
    Task<UserBookResponse> AddToShelf(Guid userId, AddToShelfRequest request);
    Task<UserBookResponse?> UpdateOnShelf(Guid userId, Guid bookId, UpdateShelfRequest request);
    Task<bool> RemoveFromShelf(Guid userId, Guid bookId);
}
