using System.Security.Claims;
using ForumFlow.Application.Common.Models;
using ForumFlow.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace ForumFlow.Api.Controllers;

[ApiController]
public abstract class ApiControllerBase : ControllerBase
{
    protected ActionResult<ApiResponse<T>> OkResponse<T>(T data, string? message = "OK") =>
        Ok(ApiResponse<T>.Ok(data, message));

    protected ActionResult<ApiResponse<T>> CreatedResponse<T>(
        T data,
        string? message = "Created"
    ) => StatusCode(StatusCodes.Status201Created, ApiResponse<T>.Ok(data, message));

    protected ActionResult<ApiResponse<IReadOnlyList<T>>> PagedResponse<T>(
        PagedResult<T> paged,
        string? message = "OK"
    ) => Ok(ApiResponse<IReadOnlyList<T>>.Ok(paged.Items, message, paged.Meta));

    protected Guid? GetCurrentUserId()
    {
        string? userIdStr =
            User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.FindFirst("sub")?.Value;
        return Guid.TryParse(userIdStr, out var userId) ? userId : null;
    }

    protected bool IsModeratorOrAdmin() =>
        User.IsInRole(nameof(UserRole.Admin)) || User.IsInRole(nameof(UserRole.Moderator));
}
