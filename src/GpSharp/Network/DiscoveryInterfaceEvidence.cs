using System.Net.NetworkInformation;

namespace GpSharp.Network;

/// <summary>Describes the interface receiving an mDNS announcement, not the HTTP route.</summary>
/// <param name="InterfaceId">Host-specific identifier of the receiving interface.</param>
/// <param name="InterfaceName">Host-provided display name of the interface.</param>
/// <param name="IPv4Index">IPv4 interface index, when available.</param>
/// <param name="IPv6Index">IPv6 interface index used to scope link-local addresses, when available.</param>
/// <param name="InterfaceType">Host network-interface classification.</param>
/// <param name="LocalLink">Classification supported by interface and USB association evidence.</param>
/// <param name="UsbAssociation">Outcome of correlating Windows USB metadata with the camera hostname.</param>
/// <param name="Diagnostic">Diagnostic information when the association cannot be established, if supplied.</param>
public sealed record DiscoveryInterfaceEvidence(
    string InterfaceId,
    string InterfaceName,
    int? IPv4Index,
    int? IPv6Index,
    NetworkInterfaceType InterfaceType,
    LocalLinkType LocalLink,
    UsbAssociationStatus UsbAssociation,
    string? Diagnostic);
