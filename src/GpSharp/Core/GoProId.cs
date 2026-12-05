namespace GpSharp.Core;

using System;

/// <summary>
/// Represents a GoPro identification based on the last four characters of its serial number.
/// </summary>
public sealed record GoProId
{
    /// <summary>The four-character serial suffix used to identify a camera during discovery.</summary>
    public string PartialSerial { get; }

    /// <summary>Creates an ID from the four-character suffix advertised by discovery.</summary>
    /// <param name="value">A four-character, non-blank serial suffix.</param>
    /// <exception cref="ArgumentException">The value is blank or not four characters long.</exception>
    public GoProId(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length != 4)
        {
            throw new ArgumentException("GoProId must be exactly 4 characters.", nameof(value));
        }
        PartialSerial = value;
    }

    /// <summary>Returns the serial suffix without adding a prefix.</summary>
    /// <returns>The four-character camera identifier.</returns>
    public override string ToString() => PartialSerial;

    /// <summary>Allows the camera identifier to be used where its serial suffix is required.</summary>
    /// <param name="id">The identifier to convert.</param>
    /// <returns>The four-character serial suffix.</returns>
    public static implicit operator string(GoProId id) => id.PartialSerial;
}
