using BookStore.UserService.Application.Common;
using BookStore.UserService.Application.DTOs;
using BookStore.UserService.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.UserService.API.Controllers;

[Authorize]
[Route("api/user/addresses")]
[Tags("User Addresses")]
public class AddressesController : BaseUserController
{
    private readonly IAddressService _addressService;

    public AddressesController(IAddressService addressService)
    {
        _addressService = addressService;
    }

    /// <summary>
    /// Get all saved delivery addresses for the logged-in user (Profile and Checkout screens).
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<List<AddressResponseDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetAllAddresses()
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized(ApiResponse<List<AddressResponseDto>>.Fail("Invalid token."));
        }

        var result = await _addressService.GetAllAddressesAsync(userId);
        return Ok(result);
    }

    /// <summary>
    /// Get a specific saved address by AddressId.
    /// </summary>
    [HttpGet("{addressId:int}")]
    [ProducesResponseType(typeof(ApiResponse<AddressResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<AddressResponseDto>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAddressById(int addressId)
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized(ApiResponse<AddressResponseDto>.Fail("Invalid token."));
        }

        var result = await _addressService.GetAddressByIdAsync(userId, addressId);
        return result.Success ? Ok(result) : NotFound(result);
    }

    /// <summary>
    /// Add a new delivery address (Home / Work / Other).
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<AddressResponseDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<AddressResponseDto>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> AddAddress([FromBody] AddressRequestDto request)
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized(ApiResponse<AddressResponseDto>.Fail("Invalid token."));
        }

        var result = await _addressService.AddAddressAsync(userId, request);
        if (!result.Success)
        {
            return BadRequest(result);
        }

        return CreatedAtAction(nameof(GetAddressById), new { addressId = result.Data!.AddressId }, result);
    }

    /// <summary>
    /// Update an existing saved address.
    /// </summary>
    [HttpPut("{addressId:int}")]
    [ProducesResponseType(typeof(ApiResponse<AddressResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<AddressResponseDto>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateAddress(int addressId, [FromBody] AddressRequestDto request)
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized(ApiResponse<AddressResponseDto>.Fail("Invalid token."));
        }

        var result = await _addressService.UpdateAddressAsync(userId, addressId, request);
        return result.Success ? Ok(result) : NotFound(result);
    }

    /// <summary>
    /// Delete a saved address.
    /// </summary>
    [HttpDelete("{addressId:int}")]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteAddress(int addressId)
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized(ApiResponse<string>.Fail("Invalid token."));
        }

        var result = await _addressService.DeleteAddressAsync(userId, addressId);
        return result.Success ? Ok(result) : NotFound(result);
    }
}
