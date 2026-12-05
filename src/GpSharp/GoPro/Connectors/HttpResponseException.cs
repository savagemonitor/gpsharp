namespace GpSharp.GoPro.Connectors;

using System;
using System.Net;
using System.Net.Http;

/// <summary>
/// Represents an unsuccessful HTTP response and retains its body for protocol-specific errors.
/// </summary>
public sealed class HttpResponseException : HttpRequestException
{
    /// <summary>The HTTP status received from the camera, preserved separately for protocol handlers.</summary>
    public HttpStatusCode ResponseStatusCode { get; }
    /// <summary>The response body, which may contain structured Open GoPro error details.</summary>
    public string ResponseBody { get; }

    /// <summary>Retains the response information needed to decode camera-specific errors.</summary>
    /// <param name="statusCode">The unsuccessful HTTP response status.</param>
    /// <param name="responseBody">Unmodified response body; it must not be null.</param>
    public HttpResponseException(HttpStatusCode statusCode, string responseBody)
        : base($"The HTTP request failed with status code {(int)statusCode} ({statusCode}).", null, statusCode)
    {
        ResponseStatusCode = statusCode;
        ResponseBody = responseBody ?? throw new ArgumentNullException(nameof(responseBody));
    }
}
