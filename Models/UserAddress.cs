using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookStore.UserService.Models;

/// <summary>
/// Address types supported in the Bookstore UI (Home, Work, Other).
/// </summary>
public enum AddressType
{
    Home = 1,
    Work = 2,
    Other = 3
}

/// <summary>
/// Represents a saved delivery address belonging to a user.
/// </summary>
public class UserAddress
{
    [Key]
    public int AddressId { get; set; }

    [Required]
    public int UserId { get; set; }

    [ForeignKey(nameof(UserId))]
    public User? User { get; set; }

    [Required]
    [MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string MobileNumber { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string Address { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string City { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string State { get; set; } = string.Empty;

    [Required]
    public AddressType Type { get; set; } = AddressType.Home;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
