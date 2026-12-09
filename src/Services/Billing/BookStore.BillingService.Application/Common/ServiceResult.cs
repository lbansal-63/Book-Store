namespace BookStore.BillingService.Application.Common;

/// <summary>
/// Pairs an HTTP status code with the standard <see cref="ApiResponse{T}"/> envelope.
/// </summary>
public class ServiceResult<T>
{
    public int StatusCode { get; init; }
    public ApiResponse<T> Response { get; init; } = null!;

    public static ServiceResult<T> Ok(T data, string message = "Success") =>
        new() { StatusCode = 200, Response = ApiResponse<T>.Ok(data, message) };

    public static ServiceResult<T> Created(T data, string message = "Created") =>
        new() { StatusCode = 201, Response = ApiResponse<T>.Ok(data, message) };

    public static ServiceResult<T> BadRequest(string message) =>
        new() { StatusCode = 400, Response = ApiResponse<T>.Fail(message) };

    public static ServiceResult<T> NotFound(string message) =>
        new() { StatusCode = 404, Response = ApiResponse<T>.Fail(message) };

    public static ServiceResult<T> Fail(int statusCode, string message) =>
        new() { StatusCode = statusCode, Response = ApiResponse<T>.Fail(message) };
}
