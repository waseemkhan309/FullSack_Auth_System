using Backend_Auth_System.Models;
using Microsoft.AspNetCore.Diagnostics;

namespace Backend_Auth_System.Exceptions;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    // ✅ This runs AUTOMATICALLY when any exception is thrown
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,       // ← the exception that was thrown
        CancellationToken cancellationToken)
    {
        // 👇 Figure out which status code to return
        var (statusCode, message) = exception switch
        {
            // 404
            UserNotFoundException ex => (404, ex.Message),

            // 400
            EmailAlreadyExistsException ex => (400, ex.Message),
            PasswordMismatchException ex => (400, ex.Message),
            WeakPasswordException ex => (400, ex.Message),
            InvalidOtpException ex => (400, ex.Message),
            InvalidResetTokenException ex => (400, ex.Message),
            InvalidPasswordException ex => (400, ex.Message),

            // 401
            InvalidCredentialsException ex => (401, ex.Message),
            InvalidTokenException ex => (401, ex.Message),
            InvalidRefreshTokenException ex => (401, ex.Message),
            EmailNotVerifiedException ex => (401, ex.Message),

            // 403
            AccountDeactivatedException ex => (403, ex.Message),
            ForbiddenException ex => (403, ex.Message),

            // 429
            TooManyAttemptsException ex => (429, ex.Message),

            // 503
            DatabaseException ex => (503, ex.Message),

            // 500 - unexpected crash
            _ => (500, "Something went wrong on our end.")
        };

        // Log only real server crashes
        if (statusCode == 500)
            _logger.LogError(exception, "Unhandled exception occurred");

        // 👇 Send the SAME ApiResponse format as success responses
        httpContext.Response.StatusCode = statusCode;
        httpContext.Response.ContentType = "application/json";

        var response = ApiResponse<object>.Fail(message, statusCode);
        await httpContext.Response.WriteAsJsonAsync(response, cancellationToken);

        return true; // ✅ tells .NET "I handled this error"
    }
}