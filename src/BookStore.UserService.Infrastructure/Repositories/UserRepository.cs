using BookStore.UserService.Domain.Entities;
using BookStore.UserService.Domain.Interfaces;
using BookStore.UserService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BookStore.UserService.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly UserDbContext _dbContext;

    public UserRepository(UserDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<bool> ExistsByEmailAsync(string normalizedEmail) =>
        _dbContext.Users.AnyAsync(u => u.EmailId == normalizedEmail);

    public Task<bool> ExistsByIdAsync(int userId) =>
        _dbContext.Users.AnyAsync(u => u.UserId == userId);

    public Task<User?> GetByIdAsync(int userId, bool trackChanges = false)
    {
        var query = trackChanges ? _dbContext.Users : _dbContext.Users.AsNoTracking();
        return query.FirstOrDefaultAsync(u => u.UserId == userId);
    }

    public Task<User?> GetByEmailAsync(string normalizedEmail) =>
        _dbContext.Users.FirstOrDefaultAsync(u => u.EmailId == normalizedEmail);

    public Task<User?> GetByResetTokenAsync(string resetToken) =>
        _dbContext.Users.FirstOrDefaultAsync(u => u.ResetToken == resetToken);

    public async Task AddAsync(User user) =>
        await _dbContext.Users.AddAsync(user);

    public Task SaveChangesAsync() =>
        _dbContext.SaveChangesAsync();
}
