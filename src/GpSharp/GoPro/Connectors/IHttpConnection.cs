using System;
using System.Threading;
using System.Threading.Tasks;

namespace GpSharp.GoPro.Connectors;

/// <summary>
/// Interface for HTTP communication with a GoPro device.
/// </summary>
public interface IHttpConnection : IDisposable
{
    /// <summary>Sends a GET to the camera and returns the successful response body.</summary>
    /// <param name="path">Camera-relative Open GoPro HTTP path and query.</param>
    /// <returns>The response body as text; HTTP and transport errors propagate.</returns>
    Task<string> GetAsync(string path);

    /// <summary>Requests a camera endpoint with cancellation support.</summary>
    /// <remarks>The default implementation checks cancellation before delegating to the non-cancellable overload.</remarks>
    /// <param name="path">Camera-relative Open GoPro HTTP path and query.</param>
    /// <param name="cancellationToken">Cancels before delegation; implementations may support in-flight cancellation.</param>
    /// <returns>The successful response body as text.</returns>
    async Task<string> GetAsync(string path, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return await GetAsync(path).ConfigureAwait(false);
    }

    /// <summary>Sends a JSON POST to a camera endpoint.</summary>
    /// <param name="path">Camera-relative HTTP path.</param>
    /// <param name="content">Value serialized as the request's JSON body.</param>
    /// <returns>The successful response body as text.</returns>
    Task<string> PostAsync(string path, object content);
    /// <summary>Sends a JSON PUT to a camera endpoint.</summary>
    /// <typeparam name="T">Type used to serialize the request body.</typeparam>
    /// <param name="path">Camera-relative HTTP path.</param>
    /// <param name="content">Value serialized as the request's JSON body.</param>
    /// <returns>The successful response body as text.</returns>
    Task<string> PutAsync<T>(string path, T content);
}
