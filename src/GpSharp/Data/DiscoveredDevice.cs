namespace GpSharp.Data;

using System;
using GpSharp.Core;
using GpSharp.Network;

/// <summary>
/// Represents a device discovered on the network.
/// </summary>
public class DiscoveredDevice
{
    /// <summary>The serial suffix used by the SDK to cache a camera handle.</summary>
    public GoProId Id { get; }
    /// <summary>The discovery hostname or name advertised by the camera.</summary>
    public string Name { get; }
    /// <summary>The endpoint address, including an IPv6 scope when required and available.</summary>
    public string IpAddress { get; }
    /// <summary>The advertised HTTP service port.</summary>
    public int Port { get; }
    /// <summary>The reported hardware address, or a placeholder when discovery cannot establish it.</summary>
    public string MacAddress { get; }
    /// <summary>The reported model, or a placeholder when discovery cannot establish it.</summary>
    public string Model { get; }

    /// <summary>The connection classification; it can remain unknown when discovery lacks proof.</summary>
    public ConnectionType ConnectionType { get; }
    /// <summary>Evidence about the receiving host interface, not necessarily the HTTP route.</summary>
    public DiscoveryInterfaceEvidence? DiscoveryInterface { get; }
    /// <summary>The mDNS service instance, when present in the announcement.</summary>
    public string? ServiceInstance { get; }

    /// <summary>Captures discovery information without opening a connection to the camera.</summary>
    /// <param name="id">Serial suffix used as the camera identifier.</param>
    /// <param name="name">Advertised name or hostname.</param>
    /// <param name="ipAddress">Address to use for HTTP, including a scope for link-local IPv6.</param>
    /// <param name="port">Advertised HTTP port.</param>
    /// <param name="macAddress">Known hardware address or an explicit placeholder.</param>
    /// <param name="model">Known camera model or an explicit placeholder.</param>
    /// <param name="connectionType">Transport classification, if established.</param>
    /// <param name="discoveryInterface">Optional evidence from the receiving host interface.</param>
    /// <param name="serviceInstance">Optional mDNS service instance name.</param>
    public DiscoveredDevice(GoProId id, string name, string ipAddress, int port, string macAddress, string model, ConnectionType connectionType = ConnectionType.Unknown, DiscoveryInterfaceEvidence? discoveryInterface = null, string? serviceInstance = null)
    {
        Id = id;
        Name = name;
        IpAddress = ipAddress;
        Port = port;
        MacAddress = macAddress;
        Model = model;
        ConnectionType = connectionType;
        DiscoveryInterface = discoveryInterface;
        ServiceInstance = serviceInstance;
    }
}
