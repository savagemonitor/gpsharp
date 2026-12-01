namespace GpSharp.Core;

/// <summary>
/// Represents a successful operation that does not return a value.
/// </summary>
public sealed class Unit
{
    /// <summary>Shared value used by successful operations that have no payload.</summary>
    public static Unit Value { get; } = new();

    /// <summary>Prevents additional instances of the shared success marker.</summary>
    private Unit()
    {
    }
}
