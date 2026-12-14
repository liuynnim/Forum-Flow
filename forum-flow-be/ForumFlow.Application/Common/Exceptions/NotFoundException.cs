namespace ForumFlow.Application.Common.Exceptions;

public sealed class NotFoundException : AppException
{
    public NotFoundException(string message, string errorCode = "NOT_FOUND")
        : base(message, 404, errorCode) { }

    public NotFoundException(string resourceName, object key, string errorCode = "NOT_FOUND")
        : base($"Không tìm thấy {resourceName} ({key})!", 404, errorCode) { }
}
