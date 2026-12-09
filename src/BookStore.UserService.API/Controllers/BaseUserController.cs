using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.UserService.API.Controllers;

[ApiController]
public abstract class BaseUserController : ControllerBase
{
    protected bool TryGetCurrentUserId(out int userId)
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(claim, out userId);
    }
}
