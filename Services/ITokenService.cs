using BookStore.UserService.Models;

namespace BookStore.UserService.Services;

public interface ITokenService
{
    (string Token, DateTime ExpiresAt) GenerateToken(User user);
}
