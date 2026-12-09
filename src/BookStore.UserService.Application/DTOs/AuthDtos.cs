using System.ComponentModel.DataAnnotations;

namespace BookStore.UserService.Application.DTOs;

public class RegisterRequestDto
{
    [Required(ErrorMessage = "Enter full name")]
    [MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email Id is required")]
    [EmailAddress(ErrorMessage = "Invalid Email Id")]
    [MaxLength(150)]
    public string EmailId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required")]
    [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Mobile Number is required")]
    [MaxLength(20)]
    public string MobileNumber { get; set; } = string.Empty;
}

public class LoginRequestDto
{
    [Required(ErrorMessage = "Email Id is required")]
    [EmailAddress]
    public string EmailId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required")]
    public string Password { get; set; } = string.Empty;
}

public class AuthResponseDto
{
    public int UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string EmailId { get; set; } = string.Empty;
    public string MobileNumber { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
}

public class ForgotPasswordRequestDto
{
    [Required(ErrorMessage = "Email Id is required")]
    [EmailAddress]
    public string EmailId { get; set; } = string.Empty;
}

public class ResetPasswordRequestDto
{
    [Required(ErrorMessage = "Reset token is required")]
    public string ResetToken { get; set; } = string.Empty;

    [Required(ErrorMessage = "New password is required")]
    [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
    public string NewPassword { get; set; } = string.Empty;
}
