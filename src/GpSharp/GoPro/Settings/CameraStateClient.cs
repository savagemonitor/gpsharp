namespace GpSharp.GoPro.Settings;

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using GpSharp.Core;
using GpSharp.Data;
using GpSharp.GoPro.Connectors;

/// <summary>Reads Open GoPro camera-state snapshots while retaining unknown IDs and JSON values.</summary>
internal sealed class CameraStateClient
{
    private readonly IHttpConnection _connection;

    /// <summary>Uses the shared HTTP connection for state requests.</summary>
    /// <param name="connection">Transport connected to the target camera endpoint.</param>
    internal CameraStateClient(IHttpConnection connection)
    {
        _connection = connection;
    }

    /// <summary>Fetches and parses a fresh snapshot rather than caching camera state.</summary>
    /// <param name="cancellationToken">Cancels the HTTP request.</param>
    /// <returns>The raw snapshot, or a transport or malformed-response failure.</returns>
    internal async Task<Result<CameraState>> GetAsync(CancellationToken cancellationToken)
    {
        try
        {
            var json = await _connection.GetAsync("/gopro/camera/state", cancellationToken).ConfigureAwait(false);
            if (json is null)
            {
                throw new JsonException("The camera state response was null.");
            }

            using var document = JsonDocument.Parse(json);
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object)
            {
                throw new JsonException("The camera state response must be a JSON object.");
            }

            var settings = ParseValues(root, "settings");
            var statuses = ParseValues(root, "status");
            return Result<CameraState>.Success(new CameraState(settings, statuses));
        }
        catch (HttpRequestException error)
        {
            return Result<CameraState>.Failure(error);
        }
        catch (JsonException error)
        {
            return Result<CameraState>.Failure(error);
        }
    }

    /// <summary>Parses an ID-keyed state object and clones values so they outlive the source document.</summary>
    /// <param name="root">Parsed camera-state response object.</param>
    /// <param name="propertyName">The protocol's <c>settings</c> or <c>status</c> object name.</param>
    /// <returns>The non-negative ID map with independent raw JSON values.</returns>
    /// <exception cref="JsonException">The object is absent, malformed, or has invalid or duplicate IDs.</exception>
    private static Dictionary<int, JsonElement> ParseValues(JsonElement root, string propertyName)
    {
        if (!root.TryGetProperty(propertyName, out var values) || values.ValueKind != JsonValueKind.Object)
        {
            throw new JsonException($"The camera state response must contain a '{propertyName}' object.");
        }

        var parsed = new Dictionary<int, JsonElement>();
        foreach (var property in values.EnumerateObject())
        {
            if (!int.TryParse(property.Name, NumberStyles.None, CultureInfo.InvariantCulture, out var id))
            {
                throw new JsonException($"The camera state contains an invalid {propertyName} ID '{property.Name}'.");
            }

            if (!parsed.TryAdd(id, property.Value.Clone()))
            {
                throw new JsonException($"The camera state contains duplicate {propertyName} ID '{property.Name}'.");
            }
        }

        return parsed;
    }
}
