namespace GpSharp.Data;

using System;
using System.Collections.Generic;
using System.Linq;
using GpSharp.GoPro.Settings.Options;
using System.Collections.ObjectModel;

/// <summary>
/// Canonical setting and status names published by Open GoPro.
/// </summary>
/// <remarks>
/// Catalog entries are metadata only. CameraState continues to preserve raw protocol IDs and JSON
/// values, and an absent entry means the current public catalog has no authoritative mapping.
/// </remarks>
public static class OpenGoProProtocolCatalog
{
    private const string SettingsDocumentation = "https://gopro.github.io/OpenGoPro/docs/ble/settings/#setting-";
    private const string StatusesDocumentation = "https://gopro.github.io/OpenGoPro/docs/ble/statuses/#status-";
    private const string SettingsSdkSource =
        "https://github.com/gopro/OpenGoPro/blob/0f963572611c4410a15678531e9681a6ff874edb/demos/kotlin/kmp_sdk/wsdk/src/commonMain/kotlin/com/gopro/open_gopro/entity/queries/Settings.kt";
    private const string StatusesSdkSource =
        "https://github.com/gopro/OpenGoPro/blob/0f963572611c4410a15678531e9681a6ff874edb/demos/kotlin/kmp_sdk/wsdk/src/commonMain/kotlin/com/gopro/open_gopro/entity/queries/Statuses.kt";
    private const string StatusesTypeSource =
        "https://github.com/gopro/OpenGoPro/blob/0f963572611c4410a15678531e9681a6ff874edb/demos/python/sdk_wireless_camera_control/open_gopro/api/ble_statuses.py";

    private static readonly IReadOnlyDictionary<int, CameraProtocolValueMetadata> Settings =
        new ReadOnlyDictionary<int, CameraProtocolValueMetadata>(CreateSettings());

    private static readonly IReadOnlyDictionary<int, CameraProtocolValueMetadata> Statuses =
        new ReadOnlyDictionary<int, CameraProtocolValueMetadata>(CreateStatuses());

    /// <summary>
    /// Gets canonical metadata for a documented setting ID, or null when the ID is not in the
    /// published setting catalog.
    /// </summary>
    /// <param name="settingId">Open GoPro setting identifier from a camera response.</param>
    /// <returns>Static published metadata, or null for an uncataloged identifier.</returns>
    public static CameraProtocolValueMetadata? GetSetting(int settingId) =>
        Settings.TryGetValue(settingId, out var metadata) ? metadata : null;

    /// <summary>
    /// Gets metadata for a published setting enum, or null if the enum is not registered.
    /// </summary>
    /// <typeparam name="TEnum">Setting-specific enum to locate in the catalog.</typeparam>
    /// <returns>The associated published metadata, or null for an unregistered enum.</returns>
    public static CameraProtocolValueMetadata? GetSetting<TEnum>() where TEnum : struct, Enum =>
        Settings.Values.FirstOrDefault(metadata => metadata.ClrType == typeof(TEnum));

    /// <summary>
    /// Gets canonical metadata for a documented status ID, or null when the ID is not in the
    /// published status catalog.
    /// </summary>
    /// <param name="statusId">Open GoPro status identifier from a camera response.</param>
    /// <returns>Static published metadata, or null for an uncataloged identifier.</returns>
    public static CameraProtocolValueMetadata? GetStatus(int statusId) =>
        Statuses.TryGetValue(statusId, out var metadata) ? metadata : null;

    /// <summary>
    /// Gets the canonical display name for a documented setting, or null when it has no published mapping.
    /// </summary>
    /// <param name="settingId">Open GoPro setting identifier.</param>
    /// <returns>The published name, or null when the ID is uncataloged.</returns>
    public static string? GetSettingDisplayName(int settingId) =>
        GetSetting(settingId)?.Name;

    /// <summary>
    /// Gets the canonical display name for a documented status, or null when it has no published mapping.
    /// </summary>
    /// <param name="statusId">Open GoPro status identifier.</param>
    /// <returns>The published name, or null when the ID is uncataloged.</returns>
    public static string? GetStatusDisplayName(int statusId) =>
        GetStatus(statusId)?.Name;

    /// <summary>Builds the published setting catalog independently of any connected camera's capabilities.</summary>
    /// <returns>Metadata keyed by Open GoPro setting ID.</returns>
    private static Dictionary<int, CameraProtocolValueMetadata> CreateSettings()
    {
        var entries = new[]
        {
            Setting<VideoResolution>(2, "Video Resolution", "Integer enum option", null),
            Setting<FramesPerSecond>(3, "Frames Per Second", "Integer enum option", null),
            Setting<VideoTimelapseRate>(5, "Video Timelapse Rate", "Integer enum option",
                "How frequently a frame is captured during Video Timelapse."),
            Setting<PhotoTimelapseRate>(30, "Photo Timelapse Rate", "Integer enum option", null),
            Setting<NightlapseRate>(32, "Nightlapse Rate", "Integer enum option", null),
            Setting<WebcamDigitalLenses>(43, "Webcam Digital Lenses", "Integer enum option", null),
            Setting<AutoPowerDown>(59, "Auto Power Down", "Integer enum option", null),
            Setting<GPS>(83, "GPS", "Integer enum option", null),
            Setting(88, "LCD Brightness", "Integer percentage",
                "LCD brightness is a percentage from 10 through 100."),
            Setting<LED>(91, "LED", "Integer enum option", null),
            Setting<VideoAspectRatio>(108, "Video Aspect Ratio", "Integer enum option", null),
            Setting<VideoLens>(121, "Video Lens", "Integer enum option", null),
            Setting<PhotoLens>(122, "Photo Lens", "Integer enum option", null),
            Setting<TimeLapseDigitalLenses>(123, "Time Lapse Digital Lenses", "Integer enum option", null),
            Setting<PhotoOutput>(125, "Photo Output", "Integer enum option", null),
            Setting<MediaFormat>(128, "Media Format", "Integer enum option", null),
            Setting<AntiFlicker>(134, "Anti-Flicker", "Integer enum option", null),
            Setting<Hypersmooth>(135, "Hypersmooth", "Integer enum option", null),
            Setting<VideoHorizonLeveling>(150, "Video Horizon Leveling", "Integer enum option", null),
            Setting<PhotoHorizonLeveling>(151, "Photo Horizon Leveling", "Integer enum option", null),
            Setting<VideoDuration>(156, "Video Duration", "Integer enum option", null),
            Setting<MultiShotDuration>(157, "Multi Shot Duration", "Integer enum option", null),
            Setting<MaxLens>(162, "Max Lens", "Integer enum option", null),
            Setting<HindSight>(167, "HindSight", "Integer enum option", null),
            Setting(168, "Scheduled Capture", "Integer bitfield",
                "A bitfield: bit 0 enables scheduled capture, bit 1 selects 24-hour format, bits 2-8 encode minutes, and bits 9-13 encode hours."),
            Setting<PhotoSingleInterval>(171, "Photo Single Interval", "Integer enum option", null),
            Setting<PhotoIntervalDuration>(172, "Photo Interval Duration", "Integer enum option", null),
            Setting<VideoPerformanceMode>(173, "Video Performance Mode", "Integer enum option", null),
            Setting<ControlMode>(175, "Control Mode", "Integer enum option", null),
            Setting<EasyModeSpeed>(176, "Easy Mode Speed", "Integer enum option", null),
            Setting<EnableNightPhoto>(177, "Enable Night Photo", "Integer enum option", null),
            Setting<WirelessBand>(178, "Wireless Band", "Integer enum option", null),
            Setting<StarTrailsLength>(179, "Star Trails Length", "Integer enum option", null),
            Setting<SystemVideoMode>(180, "System Video Mode", "Integer enum option", null),
            Setting<VideoBitRate>(182, "Video Bit Rate", "Integer enum option", null),
            Setting<BitDepth>(183, "Bit Depth", "Integer enum option", null),
            Setting<Profiles>(184, "Profiles", "Integer enum option", null),
            Setting<VideoEasyMode>(186, "Video Easy Mode", "Integer enum option", null),
            Setting<LapseMode>(187, "Lapse Mode", "Integer enum option", null),
            Setting<MaxLensMod>(189, "Max Lens Mod", "Integer enum option", null),
            Setting<MaxLensModEnable>(190, "Max Lens Mod Enable", "Integer enum option", null),
            Setting<EasyNightPhoto>(191, "Easy Night Photo", "Integer enum option", null),
            Setting<MultiShotAspectRatio>(192, "Multi Shot Aspect Ratio", "Integer enum option", null),
            Setting<Framing>(193, "Framing", "Integer enum option", null),
            Setting<CameraMode>(194, "Camera Mode", "Integer enum option", null),
            Setting<Photo360FilesExtension>(196, "360 Photo Files Extension", "Integer enum option", null),
            Setting<BeepVolume>(216, "Beep Volume", "Integer percentage", null),
            Setting<SetupScreenSaver>(219, "Setup Screen Saver", "Integer enum option", null),
            Setting<SetupLanguage>(223, "Setup Language", "Integer enum option", null),
            Setting<PhotoMode>(227, "Photo Mode", "Integer enum option", null),
            Setting<VideoFraming>(232, "Video Framing", "Integer enum option", null),
            Setting<MultiShotFraming>(233, "Multi Shot Framing", "Integer enum option", null),
            Setting<FrameRate>(234, "Frame Rate", "Integer enum option", null),
            Setting<AutomaticWiFiAccessPoint>(236, "Automatic Wi-Fi Access Point", "Integer enum option", null),
            Setting<AutoPowerOnUSB>(237, "Auto Power On USB", "Integer enum option", null),
            Setting(239, "General Sub Mode"),
            Setting(256, "Image Tuning"),
            Setting(257, "Subject Tracking"),
            Setting(273, "Output"),
        };

        return ToDictionary(entries);
    }

    /// <summary>Builds status metadata from Open GoPro documentation and pinned SDK sources.</summary>
    /// <returns>Metadata keyed by Open GoPro status ID.</returns>
    private static Dictionary<int, CameraProtocolValueMetadata> CreateStatuses()
    {
        var entries = new[]
        {
            Status(1, "Battery Present", "Boolean", "Is the system's internal battery present?"),
            Status(2, "Internal Battery Bars", "Enum", null,
                (0, "ZERO"), (1, "ONE"), (2, "TWO"), (3, "THREE"), (4, "CHARGING")),
            Status(6, "Overheating", "Boolean", "Is the system currently overheating?"),
            Status(8, "Busy", "Boolean", "Is the camera busy?"),
            Status(9, "Quick Capture", "Boolean", "Is Quick Capture enabled?"),
            Status(10, "Encoding", "Boolean", "Is the system currently encoding?"),
            Status(11, "LCD Lock", "Boolean", "Is LCD lock active?"),
            Status(13, "Video Encoding Duration", "Unsigned 32-bit integer",
                "Duration of the current video in seconds; zero when not encoding."),
            Status(17, "Wireless Connections Enabled", "Boolean", "Are wireless connections enabled?"),
            Status(19, "Pairing State", "Enum", null,
                (0, "NEVER_STARTED"), (1, "STARTED"), (2, "ABORTED"), (3, "CANCELLED"), (4, "COMPLETED")),
            Status(20, "Last Pairing Type", "Enum", null,
                (0, "NOT_PAIRING"), (1, "PAIRING_APP"), (2, "PAIRING_REMOTE_CONTROL"), (3, "PAIRING_BLUETOOTH_DEVICE")),
            Status(21, "Last Pairing Success", "Unsigned 32-bit integer",
                "Time since boot in milliseconds of the last successful pairing completion."),
            Status(22, "Wi-Fi Scan State", "Enum", null,
                (0, "NEVER_STARTED"), (1, "STARTED"), (2, "ABORTED"), (3, "CANCELED"), (4, "COMPLETED")),
            Status(23, "Last Wi-Fi Scan Success", "Unsigned 8-bit integer",
                "Time since boot in milliseconds that the Wi-Fi access point scan completed."),
            Status(24, "Wi-Fi Provisioning State", "Enum", null,
                (0, "NEVER_STARTED"), (1, "STARTED"), (2, "ABORTED"), (3, "CANCELED"), (4, "COMPLETED")),
            Status(26, "Remote Version", "Unsigned 8-bit integer", "Wireless remote-control version."),
            Status(27, "Remote Connected", "Boolean", "Is a wireless remote control connected?"),
            Status(28, "Pairing State (Legacy)", "Unknown"),
            Status(29, "Connected Wi-Fi SSID", "String", "Network name when the camera is operating as a Wi-Fi station."),
            Status(30, "Access Point SSID", "String", "Network name the camera advertises in access-point mode."),
            Status(31, "Connected Devices", "Unsigned 8-bit integer", "Number of wireless devices connected to the camera."),
            Status(32, "Preview Stream", "Boolean", "Is Preview Stream enabled?"),
            Status(33, "Primary Storage", "Enum", null,
                (-1, "UNKNOWN"), (0, "OK"), (1, "SD_CARD_FULL"), (2, "SD_CARD_REMOVED"),
                (3, "SD_CARD_FORMAT_ERROR"), (4, "SD_CARD_BUSY"), (8, "SD_CARD_SWAPPED")),
            Status(34, "Remaining Photos", "Unsigned 32-bit integer", "Number of photos available with current settings."),
            Status(35, "Remaining Video Time", "Unsigned 32-bit integer", "Remaining capture time in seconds with current settings."),
            Status(38, "Photos", "Unsigned 32-bit integer", "Total number of photos on the SD card."),
            Status(39, "Videos", "Unsigned 32-bit integer", "Total number of videos on the SD card."),
            Status(41, "OTA", "Enum", null,
                (0, "IDLE"), (1, "DOWNLOADING"), (2, "VERIFYING"), (3, "DOWNLOAD_FAILED"),
                (4, "VERIFY_FAILED"), (5, "READY"), (6, "GOPRO_APP_DOWNLOADING"),
                (7, "GOPRO_APP_VERIFYING"), (8, "GOPRO_APP_DOWNLOAD_FAILED"),
                (9, "GOPRO_APP_VERIFY_FAILED"), (10, "GOPRO_APP_READY")),
            Status(42, "Pending Firmware Update Cancel", "Boolean", "Is a firmware update cancellation pending?"),
            Status(45, "Locate", "Boolean", "Is the locate-camera feature active?"),
            Status(49, "Timelapse Interval Countdown", "Unsigned 32-bit integer", "Current timelapse interval countdown."),
            Status(54, "SD Card Remaining", "Unsigned 64-bit integer", "Remaining SD card space in kilobytes."),
            Status(55, "Preview Stream Available", "Boolean", "Is Preview Stream supported in the current mode?"),
            Status(56, "Wi-Fi Bars", "Unsigned 8-bit integer", "Wi-Fi signal strength in bars."),
            Status(58, "Active Hilights", "Unsigned 8-bit integer", "Number of hilights in the current video."),
            Status(59, "Time Since Last Hilight", "Unsigned 32-bit integer", "Time since boot in milliseconds of the latest hilight."),
            Status(60, "Minimum Status Poll Period", "Unsigned 32-bit integer", "Minimum recommended status polling interval in milliseconds."),
            Status(65, "Liveview Exposure Select Mode", "Enum", null,
                (0, "DISABLED"), (1, "AUTO"), (2, "ISO_LOCK"), (3, "HEMISPHERE")),
            Status(66, "Liveview Y", "Unsigned 8-bit integer", "Liveview exposure-select y coordinate in percent."),
            Status(67, "Liveview X", "Unsigned 8-bit integer", "Liveview exposure-select x coordinate in percent."),
            Status(68, "GPS Lock", "Boolean", "Does the camera currently have a GPS lock?"),
            Status(69, "AP Mode", "Boolean", "Is access-point mode enabled?"),
            Status(70, "Internal Battery Percentage", "Unsigned 8-bit integer", "Internal battery level as a percentage."),
            Status(74, "Microphone Accessory", "Enum", null,
                (0, "ACCESSORY_NOT_CONNECTED"), (1, "ACCESSORY_CONNECTED"),
                (2, "ACCESSORY_CONNECTED_AND_A_MICROPHONE_IS_PLUGGED_INTO_THE_ACCESSORY")),
            Status(75, "Zoom Level", "Unsigned 8-bit integer", "Digital zoom level as a percentage."),
            Status(76, "Wireless Band", "Enum", null, (0, "NUM_2_4_GHZ"), (1, "NUM_5_GHZ")),
            Status(77, "Zoom Available", "Boolean", "Is digital zoom available?"),
            Status(78, "Mobile Friendly", "Boolean", "Are current video settings mobile friendly?"),
            Status(79, "FTU", "Boolean", "Is the camera in its First Time Use flow?"),
            Status(81, "5GHz Available", "Boolean", "Is the 5GHz wireless band available?"),
            Status(82, "Ready", "Boolean", "Is the system fully booted and ready to accept commands?"),
            Status(83, "OTA Charged", "Boolean", "Is the internal battery sufficiently charged to start OTA?"),
            Status(85, "Cold", "Boolean", "Is the camera too cold to continue recording?"),
            Status(86, "Rotation", "Enum", null,
                (0, "NUM_0_DEGREES_UPRIGHT"), (1, "NUM_180_DEGREES_UPSIDE_DOWN"),
                (2, "NUM_90_DEGREES_LAYING_ON_RIGHT_SIDE"), (3, "NUM_270_DEGREES_LAYING_ON_LEFT_SIDE")),
            Status(88, "Zoom While Encoding", "Boolean", "Can this camera model zoom while encoding?"),
            Status(89, "Flatmode", "Unsigned 8-bit integer", "Current Flatmode ID."),
            Status(93, "Video Preset", "Unsigned 32-bit integer", "Current video preset ID."),
            Status(94, "Photo Preset", "Unsigned 32-bit integer", "Current photo preset ID."),
            Status(95, "Timelapse Preset", "Unsigned 32-bit integer", "Current timelapse preset ID."),
            Status(96, "Preset Group", "Unsigned 32-bit integer", "Current preset group ID."),
            Status(97, "Preset", "Unsigned 32-bit integer", "Current preset ID."),
            Status(98, "Preset Modified", "Unsigned 32-bit integer", "Preset change indicator."),
            Status(99, "Remaining Live Bursts", "Unsigned 32-bit integer", "Number of live bursts available with current settings."),
            Status(100, "Live Bursts", "Unsigned 32-bit integer", "Total number of live bursts on the SD card."),
            Status(101, "Capture Delay Active", "Boolean", "Is capture delay currently counting down?"),
            Status(102, "Media Mod State", "Enum", null,
                (0, "MICROPHONE_REMOVED"), (2, "MICROPHONE_ONLY"), (3, "MICROPHONE_WITH_EXTERNAL_MICROPHONE")),
            Status(103, "Time Warp Speed", "Enum", null,
                (0, "NUM_15X"), (1, "NUM_30X"), (2, "NUM_60X"), (3, "NUM_150X"),
                (4, "NUM_300X"), (5, "NUM_900X"), (6, "NUM_1800X"), (7, "NUM_2X"),
                (8, "NUM_5X"), (9, "NUM_10X"), (10, "AUTO"), (11, "NUM_1X_REALTIME"),
                (12, "NUM_1_2X_SLOW_MOTION")),
            Status(104, "Linux Core", "Boolean", "Is the system's Linux core active?"),
            Status(105, "Lens Type", "Enum", null,
                (0, "DEFAULT"), (1, "MAX_LENS"), (2, "MAX_LENS_2_0"), (3, "MAX_LENS_2_5"),
                (4, "MACRO_LENS"), (5, "ANAMORPHIC_LENS"), (6, "NEUTRAL_DENSITY_4"),
                (7, "NEUTRAL_DENSITY_8"), (8, "NEUTRAL_DENSITY_16"), (9, "NEUTRAL_DENSITY_32")),
            Status(106, "Hindsight", "Boolean", "Is Video Hindsight Capture active?"),
            Status(107, "Scheduled Capture Preset ID", "Unsigned 32-bit integer"),
            Status(108, "Scheduled Capture", "Boolean", "Is Scheduled Capture set?"),
            Status(110, "Display Mod Status", "Bitfield enum", null,
                (0, "NUM_000_DISPLAY_MOD_0_HDMI_0_DISPLAY_MOD_CONNECTED_FALSE"),
                (1, "NUM_001_DISPLAY_MOD_0_HDMI_0_DISPLAY_MOD_CONNECTED_TRUE"),
                (2, "NUM_010_DISPLAY_MOD_0_HDMI_1_DISPLAY_MOD_CONNECTED_FALSE"),
                (3, "NUM_011_DISPLAY_MOD_0_HDMI_1_DISPLAY_MOD_CONNECTED_TRUE"),
                (4, "NUM_100_DISPLAY_MOD_1_HDMI_0_DISPLAY_MOD_CONNECTED_FALSE"),
                (5, "NUM_101_DISPLAY_MOD_1_HDMI_0_DISPLAY_MOD_CONNECTED_TRUE"),
                (6, "NUM_110_DISPLAY_MOD_1_HDMI_1_DISPLAY_MOD_CONNECTED_FALSE"),
                (7, "NUM_111_DISPLAY_MOD_1_HDMI_1_DISPLAY_MOD_CONNECTED_TRUE")),
            Status(111, "SD Card Write Speed Error", "Boolean", "Is there an SD card minimum write speed error?"),
            Status(112, "SD Card Errors", "Unsigned 8-bit integer", "Number of SD card write-speed errors since boot."),
            Status(113, "Turbo Transfer", "Boolean", "Is Turbo Transfer active?"),
            Status(114, "Camera Control ID", "Enum", null,
                (0, "CAMERA_IDLE_NO_ONE_IS_ATTEMPTING_TO_CHANGE_CAMERA_SETTINGS"),
                (1, "CAMERA_CONTROL_CAMERA_IS_IN_A_MENU_OR_CHANGING_SETTINGS_TO_INTERVENE_APP_MUST_REQUEST_CONTROL"),
                (2, "CAMERA_EXTERNAL_CONTROL_AN_OUTSIDE_ENTITY_APP_HAS_CONTROL_AND_IS_IN_A_MENU_OR_MODIFYING_SETTINGS")),
            Status(115, "USB Connected", "Boolean", "Is the camera connected to a PC via USB?"),
            Status(116, "USB Controlled", "Enum", null, (0, "DISABLED"), (1, "ENABLED")),
            Status(117, "SD Card Capacity", "Unsigned 32-bit integer", "Total SD card capacity in kilobytes."),
            Status(118, "Photo Interval Capture Count", "Unsigned 32-bit integer"),
            Status(122, "Camera Name", "UTF-8 string", "Custom camera name."),
            Status(123, "Active Preset Is Custom", "Unknown"),
        };

        return ToDictionary(entries);
    }

    /// <summary>Attaches setting documentation and SDK source links to a catalog entry.</summary>
    /// <param name="id">Open GoPro setting ID.</param>
    /// <param name="name">Published setting name.</param>
    /// <param name="valueKind">Documented wire kind, when known.</param>
    /// <param name="description">Published explanation, when available.</param>
    /// <param name="options">Published numeric options and canonical names.</param>
    /// <returns>Metadata with source references appropriate for the ID.</returns>
    private static CameraProtocolValueMetadata Setting(
        int id,
        string name,
        string? valueKind = null,
        string? description = null,
        params (long Value, string Name)[] options) =>
        Create(id, name, description, valueKind, SettingsDocumentation + id,
            id <= 237 ? SettingsSdkSource : null, id <= 237 ? SettingsSdkSource : null, options);

    /// <summary>Derives static option metadata from the setting-specific protocol enum.</summary>
    /// <typeparam name="TEnum">Enum with explicit protocol values and canonical option names.</typeparam>
    /// <param name="id">Open GoPro setting ID.</param>
    /// <param name="name">Published setting name.</param>
    /// <param name="valueKind">Documented wire kind.</param>
    /// <param name="description">Published explanation, when available.</param>
    /// <returns>Metadata whose CLR type and option list correspond to the enum.</returns>
    private static CameraProtocolValueMetadata Setting<TEnum>(
        int id, string name, string valueKind, string? description) where TEnum : struct, Enum
    {
        var options = Enum.GetNames<TEnum>()
            .Select(option => (Convert.ToInt64(Enum.Parse<TEnum>(option)), option))
            .ToArray();
        return Create(id, name, description, valueKind, SettingsDocumentation + id,
            id <= 237 ? SettingsSdkSource : null, id <= 237 ? SettingsSdkSource : null, options, typeof(TEnum));
    }

    /// <summary>Attaches status documentation and pinned parser sources to a catalog entry.</summary>
    /// <param name="id">Open GoPro status ID.</param>
    /// <param name="name">Published status name.</param>
    /// <param name="valueKind">Documented wire kind, when known.</param>
    /// <param name="description">Published explanation, when available.</param>
    /// <param name="options">Published numeric options and canonical names.</param>
    /// <returns>Metadata with the applicable source references.</returns>
    private static CameraProtocolValueMetadata Status(
        int id,
        string name,
        string? valueKind = null,
        string? description = null,
        params (long Value, string Name)[] options) =>
        Create(id, name, description, valueKind, StatusesDocumentation + id,
            id <= 122 ? StatusesSdkSource : null,
            id is >= 1 and <= 122 and not 28 ? StatusesTypeSource : null, options);

    /// <summary>Freezes option tuples into read-only catalog metadata.</summary>
    /// <param name="id">Protocol identifier.</param>
    /// <param name="name">Canonical display name.</param>
    /// <param name="description">Published explanation, if available.</param>
    /// <param name="valueKind">Documented wire kind, if known.</param>
    /// <param name="documentationUrl">Open GoPro documentation URL.</param>
    /// <param name="sdkSourceUrl">Pinned SDK source URL, if available.</param>
    /// <param name="typeSourceUrl">Pinned parser source URL, if available.</param>
    /// <param name="options">Canonical names and their wire integers.</param>
    /// <param name="clrType">Specific setting enum type, or null to infer the CLR representation.</param>
    /// <returns>A metadata entry with a read-only option collection.</returns>
    private static CameraProtocolValueMetadata Create(
        int id,
        string name,
        string? description,
        string? valueKind,
        string documentationUrl,
        string? sdkSourceUrl,
        string? typeSourceUrl,
        (long Value, string Name)[] options,
        Type? clrType = null)
    {
        var mappedOptions = new CameraProtocolOption[options.Length];
        for (var index = 0; index < options.Length; index++)
        {
            mappedOptions[index] = new CameraProtocolOption(options[index].Value, options[index].Name);
        }

        return new CameraProtocolValueMetadata(
            id, name, description, valueKind, documentationUrl, sdkSourceUrl, typeSourceUrl,
            System.Array.AsReadOnly(mappedOptions), clrType);
    }

    /// <summary>Indexes catalog entries and rejects duplicate protocol IDs.</summary>
    /// <param name="entries">Published entries for one protocol category.</param>
    /// <returns>The ID-indexed metadata table.</returns>
    private static Dictionary<int, CameraProtocolValueMetadata> ToDictionary(
        IEnumerable<CameraProtocolValueMetadata> entries)
    {
        var result = new Dictionary<int, CameraProtocolValueMetadata>();
        foreach (var entry in entries)
        {
            result.Add(entry.Id, entry);
        }

        return result;
    }
}
