namespace GpSharp.Data;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

/// <summary>
/// Describes a camera protocol setting or status without changing its raw state value.
/// </summary>
public sealed class CameraProtocolValueMetadata
{
    /// <summary>
    /// Gets the numeric protocol identifier.
    /// </summary>
    public int Id { get; }

    /// <summary>
    /// Gets the canonical human-readable name.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Gets a protocol description when one is published.
    /// </summary>
    public string? Description { get; }

    /// <summary>
    /// Gets the documented wire value kind when known.
    /// </summary>
    public string? ValueKind { get; }

    /// <summary>
    /// Gets the CLR type used to decode this value when its protocol type is documented.
    /// Setting enums decode to their enum type; status enums decode to <see cref="CameraProtocolOption"/>.
    /// The raw JSON remains unchanged.
    /// </summary>
    public Type? ClrType { get; }

    /// <summary>
    /// Gets the Open GoPro BLE catalog URL for this identifier and its documented values.
    /// This is a metadata reference, not a description of the SDK's HTTP transport.
    /// </summary>
    public string DocumentationUrl { get; }

    /// <summary>
    /// Gets the pinned OpenGoPro Kotlin source URL when the SDK publishes this identifier there.
    /// </summary>
    public string? SdkSourceUrl { get; }

    /// <summary>
    /// Gets the pinned OpenGoPro Python parser source for the documented wire value type.
    /// </summary>
    public string? TypeSourceUrl { get; }

    /// <summary>
    /// Gets documented enum options. The camera's original value remains available in CameraState.
    /// </summary>
    public IReadOnlyList<CameraProtocolOption> Options { get; }

    /// <summary>Combines source references and documented options without altering raw camera values.</summary>
    /// <param name="id">Open GoPro setting or status ID.</param>
    /// <param name="name">Canonical display name.</param>
    /// <param name="description">Published explanation, when available.</param>
    /// <param name="valueKind">Documented wire kind, when known.</param>
    /// <param name="documentationUrl">Open GoPro documentation for the ID.</param>
    /// <param name="sdkSourceUrl">Pinned SDK source for the ID, when available.</param>
    /// <param name="typeSourceUrl">Pinned source for the value type, when available.</param>
    /// <param name="options">Published static enum options, not a camera capability list.</param>
    /// <param name="clrType">Specific setting enum type, or null to infer a type from <paramref name="valueKind"/>.</param>
    internal CameraProtocolValueMetadata(
        int id,
        string name,
        string? description,
        string? valueKind,
        string documentationUrl,
        string? sdkSourceUrl = null,
        string? typeSourceUrl = null,
        IReadOnlyList<CameraProtocolOption>? options = null,
        Type? clrType = null)
    {
        Id = id;
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Description = description;
        ValueKind = valueKind;
        ClrType = clrType ?? GetClrType(valueKind);
        DocumentationUrl = documentationUrl ?? throw new ArgumentNullException(nameof(documentationUrl));
        SdkSourceUrl = sdkSourceUrl;
        TypeSourceUrl = typeSourceUrl;
        Options = options ?? Array.Empty<CameraProtocolOption>();
    }

    /// <summary>
    /// Finds the documented enum option corresponding to a raw JSON integer, if one is defined.
    /// </summary>
    /// <param name="rawValue">Camera value to match without modifying it.</param>
    /// <returns>The published option, or null for unknown values or non-integer JSON.</returns>
    public CameraProtocolOption? FindOption(JsonElement rawValue)
    {
        if (rawValue.ValueKind != JsonValueKind.Number || !rawValue.TryGetInt64(out var value))
        {
            return null;
        }

        return Options.FirstOrDefault(option => option.Value == value);
    }

    /// <summary>
    /// Tries to decode a raw JSON value to the documented CLR type. Unknown IDs, unknown enum
    /// options, and values with a mismatched JSON shape return false without changing the raw value.
    /// </summary>
    /// <param name="rawValue">Original JSON value from the camera.</param>
    /// <param name="value">The decoded value on success; otherwise null.</param>
    /// <returns>Whether the value was decoded using a documented mapping.</returns>
    public bool TryGetTypedValue(JsonElement rawValue, out object? value)
    {
        value = null;
        if (ClrType?.IsEnum == true)
        {
            if (rawValue.ValueKind != JsonValueKind.Number || !rawValue.TryGetInt32(out var enumValue) ||
                !Enum.IsDefined(ClrType, enumValue))
            {
                return false;
            }

            value = Enum.ToObject(ClrType, enumValue);
            return true;
        }

        if (ClrType == typeof(bool) && rawValue.ValueKind == JsonValueKind.True)
        {
            value = true;
            return true;
        }

        if (ClrType == typeof(bool) && rawValue.ValueKind == JsonValueKind.False)
        {
            value = false;
            return true;
        }

        if (ClrType == typeof(bool) && rawValue.ValueKind == JsonValueKind.Number &&
            rawValue.TryGetByte(out var booleanValue) && booleanValue <= 1)
        {
            value = booleanValue == 1;
            return true;
        }

        if (ClrType == typeof(byte) && rawValue.ValueKind == JsonValueKind.Number &&
            rawValue.TryGetByte(out var byteValue))
        {
            value = byteValue;
            return true;
        }

        if (ClrType == typeof(uint) && rawValue.ValueKind == JsonValueKind.Number &&
            rawValue.TryGetUInt32(out var uintValue))
        {
            value = uintValue;
            return true;
        }

        if (ClrType == typeof(ulong) && rawValue.ValueKind == JsonValueKind.Number &&
            rawValue.TryGetUInt64(out var ulongValue))
        {
            value = ulongValue;
            return true;
        }

        if (ClrType == typeof(string) && rawValue.ValueKind == JsonValueKind.String)
        {
            value = rawValue.GetString();
            return value is not null;
        }

        if (ClrType == typeof(CameraProtocolOption))
        {
            value = FindOption(rawValue);
            return value is not null;
        }

        return false;
    }

    /// <summary>Maps documented wire kinds to the CLR representations supported by this catalog.</summary>
    /// <param name="valueKind">The published value-kind label.</param>
    /// <returns>The corresponding CLR type, or null if no mapping is known.</returns>
    private static Type? GetClrType(string? valueKind)
    {
        if (valueKind is null)
        {
            return null;
        }

        return valueKind switch
        {
            "Boolean" => typeof(bool),
            "Unsigned 8-bit integer" => typeof(byte),
            "Unsigned 32-bit integer" => typeof(uint),
            "Unsigned 64-bit integer" => typeof(ulong),
            "String" or "UTF-8 string" => typeof(string),
            "Enum" or "Bitfield enum" => typeof(CameraProtocolOption),
            _ when valueKind.StartsWith("Integer ", StringComparison.Ordinal) => typeof(int),
            _ => null,
        };
    }
}
