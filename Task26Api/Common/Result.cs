namespace Task26Api.Common;

public enum ErrorType
{
    None,
    Validation,
    Unauthorized,
    NotFound,
    Conflict
}

public class Result
{
    public bool IsSuccess { get; }
    public ErrorType ErrorType { get; }
    public string? Error { get; }

    protected Result(bool isSuccess, ErrorType errorType, string? error)
    {
        IsSuccess = isSuccess;
        ErrorType = errorType;
        Error = error;
    }

    public static Result Success() => new(true, ErrorType.None, null);

    public static Result Failure(ErrorType errorType, string error) => new(false, errorType, error);
}

public class Result<T> : Result
{
    public T? Value { get; }

    private Result(bool isSuccess, T? value, ErrorType errorType, string? error)
        : base(isSuccess, errorType, error)
    {
        Value = value;
    }

    public static Result<T> Success(T value) => new(true, value, ErrorType.None, null);

    public static new Result<T> Failure(ErrorType errorType, string error) => new(false, default, errorType, error);
}
