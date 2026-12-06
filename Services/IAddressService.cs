using BookStore.UserService.DTOs;

namespace BookStore.UserService.Services;

public interface IAddressService
{
    Task<ApiResponse<List<AddressResponseDto>>> GetAllAddressesAsync(int userId);
    Task<ApiResponse<AddressResponseDto>> GetAddressByIdAsync(int userId, int addressId);
    Task<ApiResponse<AddressResponseDto>> AddAddressAsync(int userId, AddressRequestDto request);
    Task<ApiResponse<AddressResponseDto>> UpdateAddressAsync(int userId, int addressId, AddressRequestDto request);
    Task<ApiResponse<string>> DeleteAddressAsync(int userId, int addressId);
}
