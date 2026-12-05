using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;

namespace GpSharp.GoPro.Connectors;

/// <summary>
/// Handles the underlying HTTP communication with a GoPro device.
/// </summary>
public class HttpConnection : IHttpConnection, IDisposable
{
    private const int HttpRetries = 5;
    private readonly HttpClient _httpClient;
    private readonly string _baseUrl;

    /// <summary>Creates a connection with an owned HTTP client.</summary>
    /// <param name="baseUrl">Absolute camera base URL used for relative endpoint paths.</param>
    public HttpConnection(string baseUrl) : this(baseUrl, new HttpClient())
    {
    }

    /// <summary>Creates a connection using an HTTP client, which is disposed with this connection.</summary>
    /// <param name="baseUrl">Camera base URL used when the client has no base address.</param>
    /// <param name="httpClient">Client used for requests; an existing base address takes precedence.</param>
    public HttpConnection(string baseUrl, HttpClient httpClient)
    {
        _baseUrl = baseUrl;
        _httpClient = httpClient;
        if (_httpClient.BaseAddress == null)
        {
            _httpClient.BaseAddress = new Uri(_baseUrl);
        }
    }

    /// <inheritdoc />
    public async Task<string> GetAsync(string path)
    {
        return await SendAsync(_ => _httpClient.GetAsync(path), CancellationToken.None, IsKnownRead(path));
    }

    /// <inheritdoc />
    public async Task<string> GetAsync(string path, CancellationToken cancellationToken)
    {
        return await SendAsync(token => _httpClient.GetAsync(path, token), cancellationToken, IsKnownRead(path));
    }

    /// <inheritdoc />
    public async Task<string> PostAsync(string path, object content)
    {
        return await SendAsync(_ => _httpClient.PostAsJsonAsync(path, content), CancellationToken.None, false);
    }

    /// <inheritdoc />
    public async Task<string> PutAsync<T>(string path, T content)
    {
        return await SendAsync(_ => _httpClient.PutAsJsonAsync(path, content), CancellationToken.None, false);
    }

    private static bool IsKnownRead(string path)
    {
        if (path is "/gopro/camera/state" or "/gopro/media/list")
        {
            return true;
        }

        const string settingPrefix = "/gopro/camera/setting?setting=";
        if (!path.StartsWith(settingPrefix, StringComparison.Ordinal) || path.Length == settingPrefix.Length)
        {
            return false;
        }

        foreach (var character in path.AsSpan(settingPrefix.Length))
        {
            if (character < '0' || character > '9')
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Retries eligible read failures up to five total attempts; other requests are sent once.</summary>
    /// <param name="send">Factory that sends a fresh request on each attempt.</param>
    /// <param name="cancellationToken">Cancels sending and response-body reading.</param>
    /// <param name="retrySafe">Whether the operation is known to have no side effects.</param>
    /// <returns>The successful response body; final HTTP failures retain their response body.</returns>
    private static async Task<string> SendAsync(
        Func<CancellationToken, Task<HttpResponseMessage>> send,
        CancellationToken cancellationToken,
        bool retrySafe)
    {
        for (var attempt = 0; ; attempt++)
        {
            try
            {
                using var response = await send(cancellationToken).ConfigureAwait(false);
                var body = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
                if (!response.IsSuccessStatusCode)
                {
                    throw new HttpResponseException(response.StatusCode, body);
                }

                return body;
            }
            catch (HttpResponseException error) when (
                (int)error.ResponseStatusCode >= (int)HttpStatusCode.InternalServerError &&
                retrySafe && attempt < HttpRetries - 1)
            {
            }
            catch (HttpRequestException error) when (
                error.StatusCode is null && retrySafe && attempt < HttpRetries - 1)
            {
            }
        }
    }

    /// <summary>Disposes the HTTP client, including one supplied by the caller.</summary>
    public void Dispose()
    {
        _httpClient.Dispose();
    }
}
