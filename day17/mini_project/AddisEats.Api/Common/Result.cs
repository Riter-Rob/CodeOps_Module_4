namespace AddisEats.Api.Common;

public class Result<T>
{
    public bool IsSuccess { get; }
    public T? Value { get; }
    public ApiError? Error { get; }

    private Result(T value)
    {
        IsSuccess = true;
        Value = value;
        Error = null;
    }

    private Result(ApiError error)
    {
        IsSuccess = false;
        Value = default;
        Error = error;
    }

    public static Result<T> Ok(T value) => new(value);
    public static Result<T> Fail(string code, string message, int status = 400)
        => new(new ApiError(code, message, status));
}

public record ApiError(string Code, string Message, int Status);
