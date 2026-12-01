namespace GpSharp.GoPro.Settings.Options;

/// <summary>
/// Published options for Nightlapse Rate (setting 32).
/// </summary>
/// <remarks>See https://gopro.github.io/OpenGoPro/docs/ble/settings/#setting-32.</remarks>
public enum NightlapseRate
{
    NUM_4_SECONDS = 4,
    NUM_5_SECONDS = 5,
    NUM_10_SECONDS = 10,
    NUM_15_SECONDS = 15,
    NUM_20_SECONDS = 20,
    NUM_30_SECONDS = 30,
    NUM_60_SECONDS = 100,
    NUM_2_MINUTES = 120,
    NUM_5_MINUTES = 300,
    NUM_30_MINUTES = 1800,
    NUM_60_MINUTES = 3600,
    AUTO = 3601,
}
