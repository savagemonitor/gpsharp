using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GpSharp.Data;

/// <summary>
/// Media list returned by the Open GoPro HTTP API.
/// </summary>
public sealed class MediaList
{
    /// <summary>Camera directories from the HTTP response's <c>media</c> array.</summary>
    [JsonPropertyName("media")]
    public IReadOnlyList<MediaDirectory> Media { get; init; } = [];

    /// <summary>Unmodeled response fields retained for forward compatibility.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalProperties { get; init; }
}

/// <summary>
/// A directory containing camera media files.
/// </summary>
public sealed class MediaDirectory
{
    /// <summary>Camera directory name from the compact <c>d</c> field.</summary>
    [JsonPropertyName("d")]
    public string Directory { get; init; } = string.Empty;

    /// <summary>Entries from the directory's <c>fs</c> array.</summary>
    [JsonPropertyName("fs")]
    public IReadOnlyList<MediaFile> Files { get; init; } = [];

    /// <summary>Unmodeled directory fields retained for forward compatibility.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalProperties { get; init; }
}

/// <summary>
/// A media file entry returned by the camera.
/// </summary>
public sealed class MediaFile
{
    /// <summary>Camera filename from the compact <c>n</c> field.</summary>
    [JsonPropertyName("n")]
    public string Name { get; init; } = string.Empty;

    /// <summary>Unparsed camera creation timestamp, or null when absent.</summary>
    [JsonPropertyName("cre")]
    public string? CreatedAt { get; init; }

    /// <summary>Unparsed camera modification timestamp, or null when absent.</summary>
    [JsonPropertyName("mod")]
    public string? ModifiedAt { get; init; }

    /// <summary>File size reported by the camera; JSON numbers and numeric strings are accepted.</summary>
    [JsonPropertyName("s")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
    public long Size { get; init; }

    /// <summary>Unmodeled file fields retained for forward compatibility.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalProperties { get; init; }
}
