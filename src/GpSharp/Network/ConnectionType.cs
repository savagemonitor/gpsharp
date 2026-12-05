namespace GpSharp.Network;

/// <summary>Camera connection classifications; unknown avoids asserting a route without evidence.</summary>
public enum ConnectionType
{
    BluetoothLowEnergy,
    WifiAccessPoint,
    WifiWLAN,
    UniversalSerialBus,
    Unknown,
}
