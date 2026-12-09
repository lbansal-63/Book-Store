using System.ComponentModel.DataAnnotations;

namespace BookStore.BooksService.Domain.Entities;

/// <summary>
/// Represents a user's rating and review for a book.
/// </summary>
public class BookReview
{
    [Key]
    public int ReviewId { get; set; }

    public int BookId { get; set; }

    public int UserId { get; set; }

    [Required]
    [MaxLength(100)]
    public string UserName { get; set; } = string.Empty;

    [Range(1, 5)]
    public int Rating { get; set; }

    [MaxLength(1000)]
    public string? Comment { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public Book Book { get; set; } = null!;
}
