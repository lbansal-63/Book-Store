using System.Security.Claims;
using BookStore.BooksService.Application.Common;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.BooksService.API.Controllers;

[ApiController]
public abstract class BaseBookController : ControllerBase
{
    protected bool TryGetCurrentUserId(out int userId)
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(claim, out userId);
    }

    protected string GetCurrentUserName() =>
        User.FindFirstValue(ClaimTypes.Name) ?? string.Empty;

    protected IActionResult FromServiceResult<T>(ServiceResult<T> result) =>
        StatusCode(result.StatusCode, result.Response);
}
