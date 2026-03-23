namespace MoviesAPI.Application.Common;

public class Result<T>
{
    public bool IsSuccess { get; private init; }
    public T? Value { get; private init; }
    public string? Error { get; private init; }
    public int? StatusCode { get; private init; }

    public static Result<T> Success(T value) => new() { IsSuccess = true, Value = value };
    public static Result<T> Failure(string error, int statusCode = 400) => new() { IsSuccess = false, Error = error, StatusCode = statusCode };
    public static Result<T> NotFound(string error = "Resource not found") => Failure(error, 404);
    public static Result<T> Forbidden(string error = "Access denied") => Failure(error, 403);
}

public class Result
{
    public bool IsSuccess { get; private init; }
    public string? Error { get; private init; }
    public int? StatusCode { get; private init; }

    public static Result Success() => new() { IsSuccess = true };
    public static Result Failure(string error, int statusCode = 400) => new() { IsSuccess = false, Error = error, StatusCode = statusCode };
    public static Result NotFound(string error = "Resource not found") => Failure(error, 404);
}
