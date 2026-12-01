using System;
using System.Collections.Generic;
using System.Linq;

namespace GpSharp.Network;

/// <summary>Correlates a Windows USB network adapter with a GoPro hostname using device metadata.</summary>
internal static class WindowsUsbAssociation
{
    /// <summary>Checks hardware, USB NCM service, parent vendor identity and matching hostname before associating an adapter.</summary>
    /// <param name="hardware">Whether Windows identifies the adapter as hardware.</param>
    /// <param name="virtualAdapter">Whether Windows identifies it as virtual.</param>
    /// <param name="service">Adapter service name, if known.</param>
    /// <param name="childId">USB network device instance ID, if known.</param>
    /// <param name="parentId">USB parent device instance ID, if known.</param>
    /// <param name="hostname">Camera host label expected to match the parent identity.</param>
    /// <returns>Whether the supplied evidence identifies the camera's USB network device.</returns>
    internal static bool Matches(bool hardware, bool virtualAdapter, string? service, string? childId, string? parentId, string hostname)
    {
        if (!hardware || virtualAdapter || !string.Equals(service, "UsbNcm", StringComparison.OrdinalIgnoreCase) ||
            childId is null || parentId is null || hostname.Length < 8)
        {
            return false;
        }

        var child = childId.Split('\\');
        var parent = parentId.Split('\\');
        if (child.Length != 3 || parent.Length != 3 ||
            !string.Equals(child[0], "USB", StringComparison.OrdinalIgnoreCase) ||
            !string.Equals(parent[0], "USB", StringComparison.OrdinalIgnoreCase) ||
            !parent[1].StartsWith("VID_2672&PID_", StringComparison.OrdinalIgnoreCase) ||
            parent[1].Length != "VID_2672&PID_005A".Length ||
            !child[1].StartsWith(parent[1] + "&MI_", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        return string.Equals(parent[2], hostname, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Requires a unique matching USB adapter to be the receiving interface.</summary>
    /// <param name="matchingInterfaces">Interface IDs whose device metadata matches the camera.</param>
    /// <param name="expectedInterface">Interface on which the mDNS announcement arrived.</param>
    /// <returns>Matched, ambiguous, or no-match association status.</returns>
    internal static UsbAssociationStatus Select(IEnumerable<Guid> matchingInterfaces, Guid expectedInterface)
    {
        var matches = matchingInterfaces.ToArray();
        return matches.Length switch
        {
            > 1 => UsbAssociationStatus.Ambiguous,
            1 when matches[0] == expectedInterface => UsbAssociationStatus.Matched,
            _ => UsbAssociationStatus.NoMatch
        };
    }
}
