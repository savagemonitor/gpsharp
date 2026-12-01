namespace GpSharp.Core;

using System;

/// <summary>
/// Represents the result of an operation which may or may not have succeeded.
/// </summary>
/// <typeparam name="T">The value type returned on success.</typeparam>
public class Result<T>
{
    /// <summary>The successful value; failures leave it at the type's default value.</summary>
    public T? Value { get; }
    /// <summary>The failure cause, or null when the operation succeeded.</summary>
    public Exception? Error { get; }

    /// <summary>Whether the operation completed without a recorded error.</summary>
    public bool IsSuccess => Error == null;

    /// <summary>Stores an operation's value and optional error for the factory methods.</summary>
    /// <param name="value">Successful value or the default value for a failure.</param>
    /// <param name="error">Failure cause, or null for success.</param>
    private Result(T? value, Exception? error = null)
    {
        Value = value;
        Error = error;
    }

    /// <summary>Wraps a completed operation's value.</summary>
    /// <param name="value">Value to expose to the caller.</param>
    /// <returns>A result with no error.</returns>
    public static Result<T> Success(T value) => new(value);
    /// <summary>Preserves the cause of an unsuccessful operation.</summary>
    /// <param name="error">The failure to expose to the caller.</param>
    /// <returns>A result whose value is the default for <typeparamref name="T"/>.</returns>
    public static Result<T> Failure(Exception error) => new(default, error);

    /// <summary>Applies the success projection or invokes the failure callback and throws.</summary>
    /// <typeparam name="TValue">The projected success value's type.</typeparam>
    /// <param name="onSuccess">Projection applied to a successful value.</param>
    /// <param name="onFailure">Callback notified of the stored error before the method throws.</param>
    /// <returns>The value produced by <paramref name="onSuccess"/>.</returns>
    /// <exception cref="InvalidOperationException">The result is a failure and the failure callback returns normally.</exception>
    public TValue Match<TValue>(Func<T, TValue> onSuccess, Action<Exception> onFailure)
    {
        if (IsSuccess) return onSuccess(Value!);
        onFailure(Error!);
        throw new InvalidOperationException("Called result.Match with failure.");
    }
}
