namespace GpSharp.GoPro.Commands;

using System.Threading.Tasks;
using GpSharp.Core;
using GpSharp.Data;

/// <summary>
/// Interface for accessing camera commands.
/// </summary>
public interface ICommandsContainer
{
    /// <summary>
    /// Invokes the Open GoPro shutter start or stop endpoint.
    /// </summary>
    /// <param name="on">True to start recording, false to stop.</param>
    /// <returns>Success or an HTTP transport failure.</returns>
    Task<Result<Unit>> SetShutterAsync(bool on);

    /// <summary>
    /// Lists media metadata without downloading or modifying the media files.
    /// </summary>
    /// <returns>The parsed media list, or an HTTP or JSON parsing failure.</returns>
    Task<Result<MediaList>> GetMediaListAsync();
}
