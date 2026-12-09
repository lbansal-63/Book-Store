using BookStore.BooksService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookStore.BooksService.Infrastructure.Persistence;

public class BookDbContext : DbContext
{
    public BookDbContext(DbContextOptions<BookDbContext> options) : base(options)
    {
    }

    public DbSet<Book> Books => Set<Book>();
    public DbSet<WishlistItem> WishlistItems => Set<WishlistItem>();
    public DbSet<BookReview> BookReviews => Set<BookReview>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasIndex(b => b.Category);
            entity.HasIndex(b => b.Title);
            entity.HasIndex(b => b.Author);
        });

        modelBuilder.Entity<WishlistItem>(entity =>
        {
            entity.HasIndex(w => new { w.UserId, w.BookId }).IsUnique();
            entity.HasOne(w => w.Book)
                  .WithMany(b => b.WishlistItems)
                  .HasForeignKey(w => w.BookId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<BookReview>(entity =>
        {
            entity.HasIndex(r => new { r.BookId, r.UserId }).IsUnique();
            entity.HasOne(r => r.Book)
                  .WithMany(b => b.Reviews)
                  .HasForeignKey(r => r.BookId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
