using BookStore.UserService.Domain.Entities;

namespace BookStore.UserService.Domain.Interfaces;

public interface IAddressRepository
{
    Task<List<UserAddress>> GetAllByUserIdAsync(int userId);
    Task<UserAddress?> GetByIdAndUserIdAsync(int addressId, int userId, bool trackChanges = false);
    Task AddAsync(UserAddress address);
    void Remove(UserAddress address);
    Task SaveChangesAsync();
}
