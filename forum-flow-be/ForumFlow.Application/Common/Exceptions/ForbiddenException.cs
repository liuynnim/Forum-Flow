namespace ForumFlow.Application.Common.Exceptions;

public sealed class ForbiddenException : AppException
{
    public ForbiddenException(
        string message = "Bạn không có quyền thực hiện hành động này!",
        string errorCode = "FORBIDDEN"
    )
        : base(message, 403, errorCode) { }
}
