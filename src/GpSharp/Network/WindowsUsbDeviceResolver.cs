using System;
using System.Collections.Generic;
using System.Management;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Text;

namespace GpSharp.Network;

/// <summary>Correlates Windows network adapters with GoPro USB device identities through CIM and Configuration Manager.</summary>
[SupportedOSPlatform("windows")]
internal static class WindowsUsbDeviceResolver
{
    /// <summary>Finds a unique USB NCM adapter matching the mDNS host and receiving interface.</summary>
    /// <param name="interfaceId">Windows interface GUID from the discovery announcement.</param>
    /// <param name="hostname">Camera host label expected in the USB parent device identity.</param>
    /// <returns>Association status and a diagnostic when correlation fails or is ambiguous.</returns>
    internal static (UsbAssociationStatus Status, string? Diagnostic) Resolve(string interfaceId, string hostname)
    {
        if (!Guid.TryParse(interfaceId, out var expectedGuid))
        {
            return (UsbAssociationStatus.Error, "The discovery interface ID is not a Windows interface GUID.");
        }

        try
        {
            using var searcher = new ManagementObjectSearcher(
                @"root\StandardCimv2",
                "SELECT InterfaceGuid, PnPDeviceID, HardwareInterface, Virtual FROM MSFT_NetAdapter");
            searcher.Options.Timeout = TimeSpan.FromSeconds(3);
            using var results = searcher.Get();
            var matches = new List<Guid>();
            foreach (ManagementObject adapter in results)
            {
                using (adapter)
                {
                    if (!Guid.TryParse(adapter["InterfaceGuid"] as string, out var guid) ||
                        adapter["PnPDeviceID"] is not string child ||
                        adapter["HardwareInterface"] is not bool hardware ||
                        adapter["Virtual"] is not bool virtualAdapter ||
                        !hardware || virtualAdapter ||
                        !child.StartsWith(@"USB\VID_2672&PID_", StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    var (service, parent) = GetDeviceProperties(child);
                    if (WindowsUsbAssociation.Matches(hardware, virtualAdapter, service, child, parent, hostname))
                    {
                        matches.Add(guid);
                    }
                }
            }

            var status = WindowsUsbAssociation.Select(matches, expectedGuid);
            return (status, status == UsbAssociationStatus.Ambiguous
                ? "Multiple USB network interfaces match this hostname."
                : null);
        }
        catch (Exception error) when (error is ManagementException or UnauthorizedAccessException or COMException or InvalidOperationException)
        {
            return (UsbAssociationStatus.Error, $"Windows network device lookup failed: {error.Message}");
        }
    }

    /// <summary>Reads the network device service and parent instance ID using Configuration Manager.</summary>
    /// <param name="child">USB network device instance ID.</param>
    /// <returns>The Windows service name and parent device instance ID.</returns>
    /// <exception cref="InvalidOperationException">Windows returns an error or invalid service property.</exception>
    private static (string Service, string Parent) GetDeviceProperties(string child)
    {
        Check(CM_Locate_DevNode(out var device, child, 0), "locating USB network device");
        var serviceBuffer = new byte[1024];
        uint size = (uint)serviceBuffer.Length;
        Check(CM_Get_DevNode_Registry_Property(device, 5, out var type, serviceBuffer, ref size, 0), "reading USB network service");
        if (type != 1 || size < 2 || size > serviceBuffer.Length)
        {
            throw new InvalidOperationException("Windows returned an invalid USB network service property.");
        }

        var service = Encoding.Unicode.GetString(serviceBuffer, 0, (int)size).TrimEnd('\0');
        Check(CM_Get_Parent(out var parent, device, 0), "locating USB device parent");
        Check(CM_Get_Device_ID_Size(out var length, parent, 0), "reading USB parent identity length");
        var parentId = new StringBuilder(checked((int)length + 1));
        Check(CM_Get_Device_ID(parent, parentId, (uint)parentId.Capacity, 0), "reading USB parent identity");
        return (service, parentId.ToString());
    }

    /// <summary>Converts a Configuration Manager error code into a diagnostic exception.</summary>
    /// <param name="result">Native result code; zero denotes success.</param>
    /// <param name="operation">Description of the failed native operation.</param>
    /// <exception cref="InvalidOperationException">The native result is nonzero.</exception>
    private static void Check(uint result, string operation)
    {
        if (result != 0)
        {
            throw new InvalidOperationException($"Configuration Manager error 0x{result:X} while {operation}.");
        }
    }

    /// <summary>Locates a Windows device node by its instance ID.</summary>
    /// <param name="device">Receives the native device-node handle.</param>
    /// <param name="deviceId">Device instance ID to locate.</param>
    /// <param name="flags">Configuration Manager lookup flags.</param>
    /// <returns>Native CONFIGRET status; zero indicates success.</returns>
    [DllImport("cfgmgr32.dll", EntryPoint = "CM_Locate_DevNodeW", CharSet = CharSet.Unicode)]
    private static extern uint CM_Locate_DevNode(out uint device, string deviceId, uint flags);

    /// <summary>Reads a Windows device-node registry property into a caller-provided buffer.</summary>
    /// <param name="device">Native device-node handle.</param>
    /// <param name="property">Configuration Manager registry property identifier.</param>
    /// <param name="type">Receives the registry value type.</param>
    /// <param name="buffer">Buffer receiving the property bytes.</param>
    /// <param name="length">Buffer capacity on entry and property size on return, in bytes.</param>
    /// <param name="flags">Configuration Manager property flags.</param>
    /// <returns>Native CONFIGRET status; zero indicates success.</returns>
    [DllImport("cfgmgr32.dll", EntryPoint = "CM_Get_DevNode_Registry_PropertyW")]
    private static extern uint CM_Get_DevNode_Registry_Property(uint device, uint property, out uint type, byte[] buffer, ref uint length, uint flags);

    /// <summary>Finds the parent of a Windows device node.</summary>
    /// <param name="parent">Receives the parent device-node handle.</param>
    /// <param name="device">Child device-node handle.</param>
    /// <param name="flags">Configuration Manager traversal flags.</param>
    /// <returns>Native CONFIGRET status; zero indicates success.</returns>
    [DllImport("cfgmgr32.dll")]
    private static extern uint CM_Get_Parent(out uint parent, uint device, uint flags);

    /// <summary>Determines the buffer length required for a device instance ID.</summary>
    /// <param name="length">Receives the character count excluding the null terminator.</param>
    /// <param name="device">Device-node handle.</param>
    /// <param name="flags">Configuration Manager query flags.</param>
    /// <returns>Native CONFIGRET status; zero indicates success.</returns>
    [DllImport("cfgmgr32.dll")]
    private static extern uint CM_Get_Device_ID_Size(out uint length, uint device, uint flags);

    /// <summary>Reads a Windows device-node instance ID.</summary>
    /// <param name="device">Device-node handle.</param>
    /// <param name="buffer">Buffer receiving the Unicode instance ID.</param>
    /// <param name="length">Buffer capacity in characters, including the null terminator.</param>
    /// <param name="flags">Configuration Manager query flags.</param>
    /// <returns>Native CONFIGRET status; zero indicates success.</returns>
    [DllImport("cfgmgr32.dll", EntryPoint = "CM_Get_Device_IDW", CharSet = CharSet.Unicode)]
    private static extern uint CM_Get_Device_ID(uint device, StringBuilder buffer, uint length, uint flags);
}
