namespace Task28Api.Common;

/// <summary>
/// The category of failure represented by a non-successful <see cref="Result"/>.
/// </summary>
public enum ErrorType
{
    /// <summary>No error; the result is successful.</summary>
    None,

    /// <summary>The request failed validation (maps to 400).</summary>
    Validation,

    /// <summary>The caller is not authenticated or the credentials were invalid (maps to 401).</summary>
    Unauthorized,

    /// <summary>The requested resource does not exist (maps to 404).</summary>
    NotFound,

    /// <summary>The request conflicts with existing state (maps to 409).</summary>
    Conflict
}

/// <summary>
/// Represents the outcome of a service operation without a return value.
/// </summary>
public class Result
{
    /// <summary>Whether the operation succeeded.</summary>
    public bool IsSuccess { get; }

    /// <summary>The category of failure, or <see cref="ErrorType.None"/> on success.</summary>
    public ErrorType ErrorType { get; }

    /// <summary>A human-readable error message, or <c>null</c> on success.</summary>
    public string? Error { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="Result"/> class.
    /// </summary>
    protected Result(bool isSuccess, ErrorType errorType, string? error)
    {
        IsSuccess = isSuccess;
        ErrorType = errorType;
        Error = error;
    }

    /// <summary>Creates a successful result.</summary>
    public static Result Success() => new(true, ErrorType.None, null);

    /// <summary>Creates a failed result with the given error category and message.</summary>
    public static Result Failure(ErrorType errorType, string error) => new(false, errorType, error);
}

/// <summary>
/// Represents the outcome of a service operation that produces a value of type <typeparamref name="T"/>.
/// </summary>
/// <typeparam name="T">The type of the value returned on success.</typeparam>
public class Result<T> : Result
{
    /// <summary>The produced value, or <c>default</c> on failure.</summary>
    public T? Value { get; }

    private Result(bool isSuccess, T? value, ErrorType errorType, string? error)
        : base(isSuccess, errorType, error)
    {
        Value = value;
    }

    /// <summary>Creates a successful result carrying the given value.</summary>
    public static Result<T> Success(T value) => new(true, value, ErrorType.None, null);

    /// <summary>Creates a failed result with the given error category and message.</summary>
    public static new Result<T> Failure(ErrorType errorType, string error) => new(false, default, errorType, error);
}
