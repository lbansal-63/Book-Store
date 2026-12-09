using System.Security.Claims;
using BookStore.BillingService.Application.Common;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.BillingService.API.Controllers;

[ApiController]
public abstract class BaseBillingController : ControllerBase
{
    protected bool TryGetCurrentUserId(out int userId)
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(claim, out userId);
    }

    protected IActionResult FromServiceResult<T>(ServiceResult<T> result) =>
        StatusCode(result.StatusCode, result.Response);
}
