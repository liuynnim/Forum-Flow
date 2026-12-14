namespace ForumFlow.Application.Common.Exceptions;

public sealed class ConflictException : AppException
{
    public ConflictException(string message, string errorCode = "CONFLICT")
        : base(message, 409, errorCode) { }
}
