using BookStore.UserService.Domain.Entities;

namespace BookStore.UserService.Application.Interfaces;

public interface ITokenService
{
    (string Token, DateTime ExpiresAt) GenerateToken(User user);
}
