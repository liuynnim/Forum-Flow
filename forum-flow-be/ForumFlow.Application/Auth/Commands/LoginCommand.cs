using ForumFlow.Application.Common.Exceptions;
using ForumFlow.Application.Common.Interfaces;
using ForumFlow.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ForumFlow.Application.Auth.Commands;

public record LoginCommand(string Email, string Password) : IRequest<AuthDto>;

public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IJwtTokenService _jwtTokenService;

    public LoginCommandHandler(IApplicationDbContext context, IJwtTokenService jwtTokenService)
    {
        _context = context;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<AuthDto> Handle(
        LoginCommand request,
        CancellationToken cancellationToken
    )
    {
        User user =
            await _context.Users.FirstOrDefaultAsync(
                u => u.Email == request.Email && u.DeletedAt == null,
                cancellationToken
            )
            ?? throw new UnauthorizedException(
                "Email hoặc mật khẩu không đúng.",
                "INVALID_CREDENTIALS"
            );

        if (user.IsBanned)
            throw new ForbiddenException("Tài khoản của bạn đã bị khóa.", "ACCOUNT_BANNED");

        if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            throw new UnauthorizedException(
                "Email hoặc mật khẩu không đúng.",
                "INVALID_CREDENTIALS"
            );

        var accessToken = _jwtTokenService.GenerateAccessToken(user);
        return new AuthDto(
            user.Id,
            user.Username,
            user.DisplayName,
            user.Email,
            user.Role.ToString(),
            accessToken
        );
    }
}
