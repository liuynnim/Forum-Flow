using ForumFlow.Application.Auth.Commands;
using ForumFlow.Application.Common.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ForumFlow.Api.Controllers;

[Route("api/auth")]
public class AuthController : ApiControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>Đăng ký tài khoản mới</summary>
    [HttpPost("register")]
    public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Register(
        [FromBody] RegisterCommand request,
        CancellationToken cancellationToken
    )
    {
        var result = await _mediator.Send(request, cancellationToken);
        return CreatedResponse(result, "Đăng ký tài khoản thành công!");
    }

    /// <summary>Đăng nhập — trả về JWT Access Token</summary>
    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Login(
        [FromBody] LoginCommand request,
        CancellationToken cancellationToken
    )
    {
        var result = await _mediator.Send(request, cancellationToken);
        return OkResponse(result, "Đăng nhập thành công!");
    }
}
