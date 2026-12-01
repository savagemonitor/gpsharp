namespace GpSharp.GoPro.Settings.Options;

/// <summary>
/// Published options for Lapse Mode (setting 187).
/// </summary>
/// <remarks>
/// The <see href="https://gopro.github.io/OpenGoPro/http/">Open GoPro HTTP API</see> documents
/// the settings transport. The <see href="https://gopro.github.io/OpenGoPro/docs/ble/settings/#setting-187">setting catalog</see>
/// documents these option values.
/// </remarks>
public enum LapseMode
{
    TIMEWARP = 0,
    STAR_TRAILS = 1,
    LIGHT_PAINTING = 2,
    VEHICLE_LIGHTS = 3,
    MAX_TIMEWARP = 4,
    MAX_STAR_TRAILS = 5,
    MAX_LIGHT_PAINTING = 6,
    MAX_VEHICLE_LIGHTS = 7,
    TIME_LAPSE_VIDEO = 8,
    NIGHT_LAPSE_VIDEO = 9,
}
