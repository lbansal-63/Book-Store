using BookStore.UserService.Domain.Entities;

namespace BookStore.UserService.Domain.Interfaces;

public interface IUserRepository
{
    Task<bool> ExistsByEmailAsync(string normalizedEmail);
    Task<bool> ExistsByIdAsync(int userId);
    Task<User?> GetByIdAsync(int userId, bool trackChanges = false);
    Task<User?> GetByEmailAsync(string normalizedEmail);
    Task<User?> GetByResetTokenAsync(string resetToken);
    Task AddAsync(User user);
    Task SaveChangesAsync();
}
