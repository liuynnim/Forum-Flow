using System.Text.Json;
using FluentValidation;
using ForumFlow.Application.Common.Exceptions;
using ForumFlow.Application.Common.Models;
using Microsoft.AspNetCore.Diagnostics;

namespace ForumFlow.Api.Middleware;

public sealed class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken
    )
    {
        if (httpContext.Response.HasStarted)
            return false;

        var (statusCode, code, message, details) = MapException(exception);

        if (statusCode >= StatusCodes.Status500InternalServerError)
        {
            _logger.LogError(
                exception,
                "Unhandled exception occurred for {Method} {Path}",
                httpContext.Request.Method,
                httpContext.Request.Path
            );
        }
        else
        {
            _logger.LogWarning(
                "Handled exception {StatusCode} ({Code}) for {Method} {Path}: {Message}",
                statusCode,
                code,
                httpContext.Request.Method,
                httpContext.Request.Path,
                message
            );
        }

        var envelope = ApiResponse<object>.Fail(code, message, details);

        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(envelope, cancellationToken);

        return true;
    }

    private static (
        int StatusCode,
        string Code,
        string Message,
        List<ValidationErrorDetail>? Details
    ) MapException(Exception exception) =>
        exception switch
        {
            ValidationException validationEx => (
                StatusCodes.Status400BadRequest,
                "VALIDATION_ERROR",
                "Dữ liệu gửi lên không hợp lệ!",
                validationEx
                    .Errors.Select(e => new ValidationErrorDetail(
                        Field: ToCamelCase(e.PropertyName),
                        Message: e.ErrorMessage
                    ))
                    .ToList()
            ),
            AppException appEx => (appEx.StatusCode, appEx.ErrorCode, appEx.Message, null),
            JsonException or BadHttpRequestException => (
                StatusCodes.Status400BadRequest,
                "BAD_REQUEST",
                "Dữ liệu gửi lên không đúng định dạng!",
                null
            ),
            UnauthorizedAccessException unauthorizedEx => (
                StatusCodes.Status401Unauthorized,
                "UNAUTHORIZED",
                unauthorizedEx.Message,
                null
            ),
            _ => (
                StatusCodes.Status500InternalServerError,
                "INTERNAL_ERROR",
                "Đã xảy ra lỗi hệ thống. Vui lòng thử lại sau.",
                null
            ),
        };

    private static string ToCamelCase(string propertyName)
    {
        if (string.IsNullOrEmpty(propertyName))
            return string.Empty;

        return char.ToLowerInvariant(propertyName[0]) + propertyName[1..];
    }
}
