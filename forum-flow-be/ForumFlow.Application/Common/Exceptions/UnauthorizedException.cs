namespace ForumFlow.Application.Common.Exceptions;

public sealed class UnauthorizedException : AppException
{
    public UnauthorizedException(
        string message = "Bạn cần đăng nhập để thực hiện hành động này!",
        string errorCode = "UNAUTHORIZED"
    )
        : base(message, 401, errorCode) { }
}
