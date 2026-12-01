namespace GpSharp.Data;

/// <summary>
/// A documented protocol enum value, retaining its original numeric value.
/// </summary>
/// <param name="Value">The integer transmitted by the camera protocol.</param>
/// <param name="Name">The canonical option name published by Open GoPro.</param>
public sealed record CameraProtocolOption(long Value, string Name);
