using System;
using System.Net.NetworkInformation;

namespace GpSharp.Network;

/// <summary>Collects host-interface evidence without assuming it proves the HTTP route.</summary>
internal static class TransportEvidenceResolver
{
    /// <summary>Recognizes Wi-Fi interfaces while leaving other unverified links unknown.</summary>
    /// <param name="type">Operating-system interface classification.</param>
    /// <returns>The supported local-link classification.</returns>
    internal static LocalLinkType ClassifyLocalLink(NetworkInterfaceType type) =>
        type == NetworkInterfaceType.Wireless80211 ? LocalLinkType.Wifi : LocalLinkType.Unknown;

    /// <summary>Attempts Windows-specific USB correlation only when platform and interface evidence are available.</summary>
    /// <param name="isWindows">Whether the caller considers Windows association available.</param>
    /// <param name="interfaceId">Receiving interface identifier, if known.</param>
    /// <param name="hostname">Camera host label used to match USB device identity.</param>
    /// <returns>The association outcome and any diagnostic supplied by the resolver.</returns>
    internal static (UsbAssociationStatus Status, string? Diagnostic) ResolveUsbAssociation(
        bool isWindows, string? interfaceId, string hostname)
    {
        if (!isWindows || interfaceId is null)
        {
            return (UsbAssociationStatus.Unavailable, null);
        }

        if (!OperatingSystem.IsWindows())
        {
            return (UsbAssociationStatus.Unavailable, "Windows device metadata is unavailable on this platform.");
        }

        return WindowsUsbDeviceResolver.Resolve(interfaceId, hostname);
    }

    /// <summary>Combines interface indexes, link classification and USB association evidence.</summary>
    /// <param name="networkInterface">Interface on which the announcement arrived, if known.</param>
    /// <param name="hostname">Camera host label used for USB correlation.</param>
    /// <returns>Interface evidence, or null when no receiving interface was provided.</returns>
    internal static DiscoveryInterfaceEvidence? Resolve(NetworkInterface? networkInterface, string hostname)
    {
        if (networkInterface is null)
        {
            return null;
        }

        var properties = networkInterface.GetIPProperties();
        var association = ResolveUsbAssociation(OperatingSystem.IsWindows(), networkInterface.Id, hostname);
        var localLink = association.Status == UsbAssociationStatus.Matched
            ? LocalLinkType.GoProUsbNetwork
            : ClassifyLocalLink(networkInterface.NetworkInterfaceType);
        return new DiscoveryInterfaceEvidence(
            networkInterface.Id,
            networkInterface.Name,
            properties.GetIPv4Properties()?.Index,
            properties.GetIPv6Properties()?.Index,
            networkInterface.NetworkInterfaceType,
            localLink,
            association.Status,
            association.Diagnostic);
    }
}
