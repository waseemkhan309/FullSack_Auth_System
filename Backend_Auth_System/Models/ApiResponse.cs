namespace Backend_Auth_System.Models;

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
    public int StatusCode { get; set; }

    // ✅ Use this when everything is OK
    public static ApiResponse<T> Ok(T? data, string message = "Success")
        => new() { Success = true, Message = message, Data = data, StatusCode = 200 };

    // ✅ Use this when something is created
    public static ApiResponse<T> Created(T? data, string message = "Created successfully")
        => new() { Success = true, Message = message, Data = data, StatusCode = 201 };

    // ❌ Use this when something goes wrong
    public static ApiResponse<T> Fail(string message, int statusCode)
        => new() { Success = false, Message = message, Data = default, StatusCode = statusCode };
}