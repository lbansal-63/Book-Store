using System.ComponentModel.DataAnnotations;

namespace BookStore.BooksService.Domain.Entities;

/// <summary>
/// Represents a book saved to a user's wishlist.
/// </summary>
public class WishlistItem
{
    [Key]
    public int WishlistItemId { get; set; }

    public int UserId { get; set; }

    public int BookId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Book Book { get; set; } = null!;
}
