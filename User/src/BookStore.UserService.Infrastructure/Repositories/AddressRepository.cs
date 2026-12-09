using BookStore.UserService.Domain.Entities;
using BookStore.UserService.Domain.Interfaces;
using BookStore.UserService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BookStore.UserService.Infrastructure.Repositories;

public class AddressRepository : IAddressRepository
{
    private readonly UserDbContext _dbContext;

    public AddressRepository(UserDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<UserAddress>> GetAllByUserIdAsync(int userId) =>
        _dbContext.UserAddresses
            .AsNoTracking()
            .Where(a => a.UserId == userId)
            .OrderByDescending(a => a.UpdatedAt)
            .ToListAsync();

    public Task<UserAddress?> GetByIdAndUserIdAsync(int addressId, int userId, bool trackChanges = false)
    {
        var query = trackChanges ? _dbContext.UserAddresses : _dbContext.UserAddresses.AsNoTracking();
        return query.FirstOrDefaultAsync(a => a.AddressId == addressId && a.UserId == userId);
    }

    public async Task AddAsync(UserAddress address) =>
        await _dbContext.UserAddresses.AddAsync(address);

    public void Remove(UserAddress address) =>
        _dbContext.UserAddresses.Remove(address);

    public Task SaveChangesAsync() =>
        _dbContext.SaveChangesAsync();
}
