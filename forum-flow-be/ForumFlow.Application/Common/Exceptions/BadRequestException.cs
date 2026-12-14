namespace ForumFlow.Application.Common.Exceptions;

public sealed class BadRequestException : AppException
{
    public BadRequestException(string message, string errorCode = "BAD_REQUEST")
        : base(message, 400, errorCode) { }
}
