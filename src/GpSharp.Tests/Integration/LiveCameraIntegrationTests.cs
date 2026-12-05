using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GpSharp.Core;
using GpSharp.Data;
using GpSharp.Network;
using Xunit;
using FluentAssertions;

namespace GpSharp.Tests.Integration;

/// <summary>
/// Integration tests that attempt to interact with real hardware or network services.
/// These tests are intended to be run in an environment where a GoPro is available.
/// </summary>
public class LiveCameraIntegrationTests
{
    [LiveCameraFact]
    public async Task DiscoverAndConnect_WithRealCamera_ShouldSucceed()
    {
        // Arrange
        using var discoveryService = new MdnsDiscovery();
        var sdk = new OgpSdk(discoveryService);
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(15)); // Limit search time

        // Act
        var discoveredDevices = new List<DiscoveredDevice>();
        var hostname = Environment.GetEnvironmentVariable("GPSHARP_LIVE_CAMERA_HOST");
        var address = Environment.GetEnvironmentVariable("GPSHARP_LIVE_CAMERA_ADDRESS");
        var port = int.Parse(Environment.GetEnvironmentVariable("GPSHARP_LIVE_CAMERA_PORT")!);

        try
        {
            await foreach (var discoveredDevice in sdk.DiscoverAsync(cts.Token))
            {
                if (string.Equals(discoveredDevice.Name, hostname, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(discoveredDevice.IpAddress, address, StringComparison.OrdinalIgnoreCase) &&
                    discoveredDevice.Port == port)
                {
                    discoveredDevices.Add(discoveredDevice);
                    break;
                }
            }
        }
        catch (OperationCanceledException)
        {
             // Expected on timeout
        }

        discoveredDevices.Should().ContainSingle("the explicitly selected camera must be discovered");

        var device = discoveredDevices[0];
        var goPro = await sdk.ConnectAsync(device);

        // Assert
        goPro.Should().NotBeNull();
        goPro.Commands.Should().NotBeNull();

        // Attempt a basic command that is likely to work if connected (e.g., get media list)
        var mediaList = await goPro.Commands.GetMediaListAsync();
        mediaList.IsSuccess.Should().BeTrue();
    }
}
