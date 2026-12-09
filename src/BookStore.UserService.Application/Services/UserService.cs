using System.Security.Cryptography;
using BookStore.UserService.Application.Common;
using BookStore.UserService.Application.DTOs;
using BookStore.UserService.Application.Interfaces;
using BookStore.UserService.Domain.Entities;
using BookStore.UserService.Domain.Interfaces;

namespace BookStore.UserService.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly ITokenService _tokenService;
    private readonly IEmailService _emailService;
    private readonly IPasswordHasher _passwordHasher;

    public UserService(
        IUserRepository userRepository,
        ITokenService tokenService,
        IEmailService emailService,
        IPasswordHasher passwordHasher)
    {
        _userRepository = userRepository;
        _tokenService = tokenService;
        _emailService = emailService;
        _passwordHasher = passwordHasher;
    }

    public async Task<ApiResponse<AuthResponseDto>> RegisterAsync(RegisterRequestDto request)
    {
        var normalizedEmail = request.EmailId.Trim().ToLowerInvariant();
        if (await _userRepository.ExistsByEmailAsync(normalizedEmail))
        {
            return ApiResponse<AuthResponseDto>.Fail("Email Id is already registered.");
        }

        var user = new User
        {
            FullName = request.FullName.Trim(),
            EmailId = normalizedEmail,
            PasswordHash = _passwordHasher.Hash(request.Password),
            MobileNumber = request.MobileNumber.Trim(),
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _userRepository.AddAsync(user);
        await _userRepository.SaveChangesAsync();

        var (token, expiresAt) = _tokenService.GenerateToken(user);
        return ApiResponse<AuthResponseDto>.Ok(MapToAuthResponse(user, token, expiresAt), "User registered successfully.");
    }

    public async Task<ApiResponse<AuthResponseDto>> LoginAsync(LoginRequestDto request)
    {
        var normalizedEmail = request.EmailId.Trim().ToLowerInvariant();
        var user = await _userRepository.GetByEmailAsync(normalizedEmail);

        if (user is null || !_passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            return ApiResponse<AuthResponseDto>.Fail("Invalid Email Id or Password.");
        }

        var (token, expiresAt) = _tokenService.GenerateToken(user);
        return ApiResponse<AuthResponseDto>.Ok(MapToAuthResponse(user, token, expiresAt), "Login successful.");
    }

    public async Task<ApiResponse<string>> ForgotPasswordAsync(ForgotPasswordRequestDto request)
    {
        var normalizedEmail = request.EmailId.Trim().ToLowerInvariant();
        var user = await _userRepository.GetByEmailAsync(normalizedEmail);
        if (user is null)
        {
            return ApiResponse<string>.Fail("No account found with this Email Id.");
        }

        var resetToken = Convert.ToHexString(RandomNumberGenerator.GetBytes(16));
        user.ResetToken = resetToken;
        user.ResetTokenExpiry = DateTime.UtcNow.AddMinutes(30);
        user.UpdatedAt = DateTime.UtcNow;

        await _userRepository.SaveChangesAsync();

        try
        {
            await _emailService.SendPasswordResetEmailAsync(user.EmailId, user.FullName, resetToken);
        }
        catch (Exception ex)
        {
            return ApiResponse<string>.Fail($"Failed to send reset email: {ex.Message}");
        }

        return ApiResponse<string>.Ok("Email sent", "Password reset token has been sent to your registered email.");
    }

    public async Task<ApiResponse<string>> ResetPasswordAsync(ResetPasswordRequestDto request)
    {
        var token = request.ResetToken.Trim();
        var user = await _userRepository.GetByResetTokenAsync(token);

        if (user is null ||
            user.ResetTokenExpiry is null ||
            user.ResetTokenExpiry < DateTime.UtcNow)
        {
            return ApiResponse<string>.Fail("Invalid or expired reset token.");
        }

        user.PasswordHash = _passwordHasher.Hash(request.NewPassword);
        user.ResetToken = null;
        user.ResetTokenExpiry = null;
        user.UpdatedAt = DateTime.UtcNow;

        await _userRepository.SaveChangesAsync();
        return ApiResponse<string>.Ok("Password reset", "Password updated successfully.");
    }

    public async Task<ApiResponse<UserProfileResponseDto>> GetProfileAsync(int userId)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user is null)
        {
            return ApiResponse<UserProfileResponseDto>.Fail("User not found.");
        }

        return ApiResponse<UserProfileResponseDto>.Ok(MapToProfileResponse(user));
    }

    public async Task<ApiResponse<UserProfileResponseDto>> UpdateProfileAsync(int userId, UpdateProfileRequestDto request)
    {
        var user = await _userRepository.GetByIdAsync(userId, trackChanges: true);
        if (user is null)
        {
            return ApiResponse<UserProfileResponseDto>.Fail("User not found.");
        }

        user.FullName = request.FullName.Trim();
        user.MobileNumber = request.MobileNumber.Trim();

        if (!string.IsNullOrWhiteSpace(request.NewPassword))
        {
            user.PasswordHash = _passwordHasher.Hash(request.NewPassword);
        }

        user.UpdatedAt = DateTime.UtcNow;
        await _userRepository.SaveChangesAsync();

        return ApiResponse<UserProfileResponseDto>.Ok(MapToProfileResponse(user), "Profile updated successfully.");
    }

    private static AuthResponseDto MapToAuthResponse(User user, string token, DateTime expiresAt) => new()
    {
        UserId = user.UserId,
        FullName = user.FullName,
        EmailId = user.EmailId,
        MobileNumber = user.MobileNumber,
        Token = token,
        ExpiresAt = expiresAt
    };

    private static UserProfileResponseDto MapToProfileResponse(User user) => new()
    {
        UserId = user.UserId,
        FullName = user.FullName,
        EmailId = user.EmailId,
        MobileNumber = user.MobileNumber,
        CreatedAt = user.CreatedAt
    };
}
