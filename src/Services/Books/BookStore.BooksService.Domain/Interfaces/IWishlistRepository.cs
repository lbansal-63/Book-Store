using BookStore.BooksService.Domain.Entities;

namespace BookStore.BooksService.Domain.Interfaces;

public interface IWishlistRepository
{
    Task<List<WishlistItem>> GetByUserIdAsync(int userId);

    Task<WishlistItem?> GetAsync(int userId, int bookId);

    Task<WishlistItem> AddAsync(WishlistItem item);

    Task DeleteAsync(WishlistItem item);
}
