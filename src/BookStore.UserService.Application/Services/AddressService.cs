using BookStore.UserService.Application.Common;
using BookStore.UserService.Application.DTOs;
using BookStore.UserService.Application.Interfaces;
using BookStore.UserService.Domain.Entities;
using BookStore.UserService.Domain.Interfaces;

namespace BookStore.UserService.Application.Services;

public class AddressService : IAddressService
{
    private readonly IUserRepository _userRepository;
    private readonly IAddressRepository _addressRepository;

    public AddressService(IUserRepository userRepository, IAddressRepository addressRepository)
    {
        _userRepository = userRepository;
        _addressRepository = addressRepository;
    }

    public async Task<ApiResponse<List<AddressResponseDto>>> GetAllAddressesAsync(int userId)
    {
        var addresses = await _addressRepository.GetAllByUserIdAsync(userId);
        var response = addresses.Select(MapToResponse).ToList();
        return ApiResponse<List<AddressResponseDto>>.Ok(response);
    }

    public async Task<ApiResponse<AddressResponseDto>> GetAddressByIdAsync(int userId, int addressId)
    {
        var address = await _addressRepository.GetByIdAndUserIdAsync(addressId, userId);
        if (address is null)
        {
            return ApiResponse<AddressResponseDto>.Fail("Address not found.");
        }

        return ApiResponse<AddressResponseDto>.Ok(MapToResponse(address));
    }

    public async Task<ApiResponse<AddressResponseDto>> AddAddressAsync(int userId, AddressRequestDto request)
    {
        if (!await _userRepository.ExistsByIdAsync(userId))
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

        await _addressRepository.AddAsync(address);
        await _addressRepository.SaveChangesAsync();

        return ApiResponse<AddressResponseDto>.Ok(MapToResponse(address), "Address added successfully.");
    }

    public async Task<ApiResponse<AddressResponseDto>> UpdateAddressAsync(int userId, int addressId, AddressRequestDto request)
    {
        var address = await _addressRepository.GetByIdAndUserIdAsync(addressId, userId, trackChanges: true);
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

        await _addressRepository.SaveChangesAsync();
        return ApiResponse<AddressResponseDto>.Ok(MapToResponse(address), "Address updated successfully.");
    }

    public async Task<ApiResponse<string>> DeleteAddressAsync(int userId, int addressId)
    {
        var address = await _addressRepository.GetByIdAndUserIdAsync(addressId, userId, trackChanges: true);
        if (address is null)
        {
            return ApiResponse<string>.Fail("Address not found.");
        }

        _addressRepository.Remove(address);
        await _addressRepository.SaveChangesAsync();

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
