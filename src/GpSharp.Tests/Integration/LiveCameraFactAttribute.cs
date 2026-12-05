using System;
using System.Net;
using Xunit;

namespace GpSharp.Tests.Integration;

public sealed class LiveCameraFactAttribute : FactAttribute
{
    public LiveCameraFactAttribute()
    {
        Skip = GetSkipReason(
            Environment.GetEnvironmentVariable("GPSHARP_LIVE_CAMERA"),
            Environment.GetEnvironmentVariable("GPSHARP_LIVE_CAMERA_HOST"),
            Environment.GetEnvironmentVariable("GPSHARP_LIVE_CAMERA_ADDRESS"),
            Environment.GetEnvironmentVariable("GPSHARP_LIVE_CAMERA_PORT"));
    }

    internal static string? GetSkipReason(string? enabled, string? host, string? address, string? port) =>
        enabled == "1" &&
        !string.IsNullOrWhiteSpace(host) &&
        IPAddress.TryParse(address, out _) &&
        int.TryParse(port, out var portNumber) && portNumber is > 0 and <= 65535
            ? null
            : "Live camera test requires explicit opt-in and target hostname, IP address, and port.";
}
