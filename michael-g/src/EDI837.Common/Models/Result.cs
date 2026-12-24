namespace EDI837.Common.Models;

public class Result
{
    protected Result(IEnumerable<string>? errors = null, Exception? exception = null)
    {
        Errors = errors?.ToArray() ?? [];
        Exception = exception;
        IsFailure = errors is not null;
    }

    public bool IsFailure { get; }
    public IReadOnlyList<string> Errors { get; }
    public Exception? Exception { get; }

    public static Result Success() => new();
    public static Result Failure(IEnumerable<string> errors) => new(errors);
    public static Result Failure(Exception ex) => new([ex.Message], ex);
    public static Result<T> Success<T>(T value) => new(value);
    public static Result<T> Failure<T>(IEnumerable<string> errors) => new(errors);
    public static Result<T> Failure<T>(Exception ex) => new([ex.Message], ex);
}

public sealed class Result<T> : Result
{
    private readonly T? _value;

    internal Result(T value) => _value = value;

    internal Result(IEnumerable<string> errors, Exception? ex = null)
        : base(errors, ex) { }

    public T Value => IsFailure
        ? throw new InvalidOperationException("A failed result has no value.")
        : _value!;
}