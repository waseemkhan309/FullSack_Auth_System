namespace Backend_Auth_System.Exceptions
{
    // 404
    public class UserNotFoundException(string message = "User not found.") : Exception(message);

    // 400
    public class EmailAlreadyExistsException(string message = "Email is already registered.") : Exception(message);
    public class PasswordMismatchException(string message = "Passwords do not match.") : Exception(message);
    public class WeakPasswordException(string message = "Password does not meet requirements.") : Exception(message);
    public class InvalidOtpException(string message = "OTP is invalid or has expired.") : Exception(message);
    public class InvalidResetTokenException(string message = "Reset token is invalid or expired.") : Exception(message);
    public class InvalidPasswordException(string message = "Password is incorrect.") : Exception(message);

    // 401
    public class InvalidCredentialsException(string message = "Invalid email or password.") : Exception(message);
    public class InvalidTokenException(string message = "Token is invalid or expired.") : Exception(message);
    public class InvalidRefreshTokenException(string message = "Refresh token is invalid or expired.") : Exception(message);
    public class EmailNotVerifiedException(string message = "Please verify your email first.") : Exception(message);

    // 403
    public class AccountDeactivatedException(string message = "Your account has been deactivated.") : Exception(message);
    public class ForbiddenException(string message = "You do not have permission.") : Exception(message);

    // 429
    public class TooManyAttemptsException(string message = "Too many attempts. Try again later.") : Exception(message);

    // 503
    public class DatabaseException(string message = "A database error occurred.") : Exception(message);
}