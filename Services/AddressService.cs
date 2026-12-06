using BookStore.UserService.Data;
using BookStore.UserService.DTOs;
using BookStore.UserService.Models;
using Microsoft.EntityFrameworkCore;

namespace BookStore.UserService.Services;

public class AddressService : IAddressService
{
    private readonly UserDbContext _dbContext;

    public AddressService(UserDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<ApiResponse<List<AddressResponseDto>>> GetAllAddressesAsync(int userId)
    {
        var addresses = await _dbContext.UserAddresses
            .AsNoTracking()
            .Where(a => a.UserId == userId)
            .OrderByDescending(a => a.UpdatedAt)
            .Select(a => MapToResponse(a))
            .ToListAsync();

        return ApiResponse<List<AddressResponseDto>>.Ok(addresses);
    }

    public async Task<ApiResponse<AddressResponseDto>> GetAddressByIdAsync(int userId, int addressId)
    {
        var address = await _dbContext.UserAddresses
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.AddressId == addressId && a.UserId == userId);

        if (address is null)
        {
            return ApiResponse<AddressResponseDto>.Fail("Address not found.");
        }

        return ApiResponse<AddressResponseDto>.Ok(MapToResponse(address));
    }

    public async Task<ApiResponse<AddressResponseDto>> AddAddressAsync(int userId, AddressRequestDto request)
    {
        var userExists = await _dbContext.Users.AnyAsync(u => u.UserId == userId);
        if (!userExists)
        {
            return ApiResponse<AddressResponseDto>.Fail("User not found.");
        }

        var address = new UserAddress
        {
            UserId = userId,
            FullName = request.FullName.Trim(),
            MobileNumber = request.MobileNumber.Trim(),
            Address = request.Address.Trim(),
            City = request.City.Trim(),
            State = request.State.Trim(),
            Type = request.Type,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _dbContext.UserAddresses.Add(address);
        await _dbContext.SaveChangesAsync();

        return ApiResponse<AddressResponseDto>.Ok(MapToResponse(address), "Address added successfully.");
    }

    public async Task<ApiResponse<AddressResponseDto>> UpdateAddressAsync(int userId, int addressId, AddressRequestDto request)
    {
        var address = await _dbContext.UserAddresses
            .FirstOrDefaultAsync(a => a.AddressId == addressId && a.UserId == userId);

        if (address is null)
        {
            return ApiResponse<AddressResponseDto>.Fail("Address not found.");
        }

        address.FullName = request.FullName.Trim();
        address.MobileNumber = request.MobileNumber.Trim();
        address.Address = request.Address.Trim();
        address.City = request.City.Trim();
        address.State = request.State.Trim();
        address.Type = request.Type;
        address.UpdatedAt = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync();
        return ApiResponse<AddressResponseDto>.Ok(MapToResponse(address), "Address updated successfully.");
    }

    public async Task<ApiResponse<string>> DeleteAddressAsync(int userId, int addressId)
    {
        var address = await _dbContext.UserAddresses
            .FirstOrDefaultAsync(a => a.AddressId == addressId && a.UserId == userId);

        if (address is null)
        {
            return ApiResponse<string>.Fail("Address not found.");
        }

        _dbContext.UserAddresses.Remove(address);
        await _dbContext.SaveChangesAsync();

        return ApiResponse<string>.Ok("Deleted", "Address deleted successfully.");
    }

    private static AddressResponseDto MapToResponse(UserAddress address) => new()
    {
        AddressId = address.AddressId,
        UserId = address.UserId,
        FullName = address.FullName,
        MobileNumber = address.MobileNumber,
        Address = address.Address,
        City = address.City,
        State = address.State,
        Type = address.Type.ToString()
    };
}
