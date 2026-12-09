using BookStore.UserService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookStore.UserService.Infrastructure.Persistence;

public class UserDbContext : DbContext
{
    public UserDbContext(DbContextOptions<UserDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<UserAddress> UserAddresses => Set<UserAddress>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(u => u.EmailId).IsUnique();
            entity.HasIndex(u => u.ResetToken);
        });

        modelBuilder.Entity<UserAddress>(entity =>
        {
            entity.Property(a => a.Type).HasConversion<string>();
            entity.HasOne(a => a.User)
                  .WithMany(u => u.Addresses)
                  .HasForeignKey(a => a.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
