namespace EDI837.Common.Models;

/// <summary>
/// Serves as a common container for a service response
/// </summary>
public class Result
{
    private Result() { }

    public object? Value { get; init; }

    public bool IsFailure { get; init; }

    public IEnumerable<string> Errors { get; init; } = [];

    public Exception? Exception { get; init; }

    /// <summary>
    /// A failed result with a collection of errors
    /// </summary>
    public static Result Failure(IEnumerable<string> errors)
        => new()
        {
            IsFailure = true,
            Errors = errors
        };

    /// <summary>
    /// A failed result that originated from an <seealso cref="Exception"/> ="Exception"/>
    /// </summary>
    public static Result Failure(Exception exception)
        => new()
        {
            IsFailure = true,
            Errors = [exception.Message],
            Exception = exception
        };

    /// <summary>
    /// Represents a <see langword="void"/> result that was successful
    /// </summary>
    public static Result Success()
        => new();

    /// <summary>
    /// A successful result that contains data
    /// </summary>
    /// <param name="value">
    /// The returned data from a call.  To strongly type it use <seealso cref="GetValue{T}"/>
    /// </param>
    public static Result Success(object? value)
        => new()
        {
            Value = value
        };

    /// <summary>
    /// Attempts to retrieve the stored value as <see cref="{T}"/>
    /// <para>
    /// Note: Returns <see langword="null""/> if no value is found or the value does not match the specified type
    /// </para>
    /// </summary>
    public T? GetValue<T>()
        => Value is T val
            ? val
            : default;
}