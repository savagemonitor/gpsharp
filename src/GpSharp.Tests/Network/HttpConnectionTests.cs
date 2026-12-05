using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using GpSharp.GoPro.Connectors;
using GpSharp.GoPro.Commands;
using GpSharp.GoPro.Settings;
using GpSharp.GoPro.Settings.Options;
using Xunit;
using FluentAssertions;

namespace GpSharp.Tests.Network;

public class HttpConnectionTests
{
    [Fact]
    public async Task GetAsync_ShouldReturnContent_WhenSuccessful()
    {
        // Arrange
        var baseUrl = "http://192.168.1.100:8080/";
        using var handler = new MockHttpMessageHandler(new HttpResponseMessage
        {
            StatusCode = HttpStatusCode.OK,
            Content = new StringContent("{\"status\":\"ok\"}")
        });
        var client = new HttpClient(handler) { BaseAddress = new Uri(baseUrl) };
        var connection = new HttpConnection(baseUrl, client);

        // Act
        var result = await connection.GetAsync("some/path");

        // Assert
        result.Should().Be("{\"status\":\"ok\"}");
    }

    [Fact]
    public async Task PostAsync_ShouldReturnContent_WhenSuccessful()
    {
        // Arrange
        var baseUrl = "http://192.168.1.100:8080/";
        using var handler = new MockHttpMessageHandler(new HttpResponseMessage
        {
            StatusCode = HttpStatusCode.OK,
            Content = new StringContent("{\"status\":\"ok\"}")
        });
        var client = new HttpClient(handler) { BaseAddress = new Uri(baseUrl) };
        var connection = new HttpConnection(baseUrl, client);

        // Act
        var result = await connection.PostAsync("some/path", new { key = "value" });

        // Assert
        result.Should().Be("{\"status\":\"ok\"}");
    }

    [Fact]
    public async Task PutAsync_ShouldReturnContent_WhenSuccessful()
    {
        // Arrange
        var baseUrl = "http://192.168.1.100:8080/";
        using var handler = new MockHttpMessageHandler(new HttpResponseMessage
        {
            StatusCode = HttpStatusCode.OK,
            Content = new StringContent("{\"status\":\"ok\"}")
        });
        var client = new HttpClient(handler) { BaseAddress = new Uri(baseUrl) };
        var connection = new HttpConnection(baseUrl, client);

        // Act
        var result = await connection.PutAsync("some/path", new { key = "value" });

        // Assert
        result.Should().Be("{\"status\":\"ok\"}");
    }

    [Fact]
    public async Task GetAsync_ShouldThrowException_WhenFailed()
    {
        // Arrange
        var baseUrl = "http://192.168.1.100:8080/";
        using var handler = new MockHttpMessageHandler(() => new HttpResponseMessage
        {
            StatusCode = HttpStatusCode.InternalServerError,
            Content = new StringContent("Error")
        });
        var client = new HttpClient(handler) { BaseAddress = new Uri(baseUrl) };
        var connection = new HttpConnection(baseUrl, client);

        // Act
        Func<Task> act = async () => await connection.GetAsync("/gopro/camera/state");

        // Assert
        await act.Should().ThrowAsync<HttpRequestException>();
        handler.SendCount.Should().Be(5);
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, false)]
    [InlineData(true, true)]
    [InlineData(false, true)]
    public async Task ShutterFailures_ShouldNeverReplay(bool start, bool transportFailure)
    {
        using var handler = FailingHandler(transportFailure);
        using var connection = new HttpConnection("http://camera.invalid/", new HttpClient(handler));
        var commands = new CommandsContainer(connection);

        var result = await commands.SetShutterAsync(start);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().BeAssignableTo<HttpRequestException>();
        handler.SendCount.Should().Be(1);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public async Task SettingFailures_ShouldNeverReplay(bool typed, bool transportFailure)
    {
        using var handler = FailingHandler(transportFailure);
        using var connection = new HttpConnection("http://camera.invalid/", new HttpClient(handler));
        var settings = new SettingsContainer(connection);

        var result = typed
            ? await settings.GetSetting<LED>().SetValueAsync(LED.ON)
            : await settings.GetSetting(91).SetValueAsync(2);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().BeAssignableTo<HttpRequestException>();
        handler.SendCount.Should().Be(1);
    }

    [Theory]
    [InlineData("GET")]
    [InlineData("POST")]
    [InlineData("PUT")]
    public async Task UnclassifiedRequests_ShouldNeverReplay(string method)
    {
        using var handler = FailingHandler(false);
        using var connection = new HttpConnection("http://camera.invalid/", new HttpClient(handler));
        Func<Task> send = method switch
        {
            "GET" => async () => await connection.GetAsync("/unknown"),
            "POST" => async () => await connection.PostAsync("/unknown", new { value = 1 }),
            _ => async () => await connection.PutAsync("/unknown", new { value = 1 })
        };

        await send.Should().ThrowAsync<HttpRequestException>();
        handler.SendCount.Should().Be(1);
    }

    [Theory]
    [InlineData("/gopro/camera/state")]
    [InlineData("/gopro/media/list")]
    [InlineData("/gopro/camera/setting?setting=91")]
    public async Task KnownReads_ShouldRetryTransportFailures(string path)
    {
        using var handler = FailingHandler(true);
        using var connection = new HttpConnection("http://camera.invalid/", new HttpClient(handler));

        Func<Task> send = async () => await connection.GetAsync(path);

        await send.Should().ThrowAsync<HttpRequestException>();
        handler.SendCount.Should().Be(5);
    }

    [Theory]
    [InlineData("/gopro/camera/state?unexpected=1")]
    [InlineData("/gopro/media/list?unexpected=1")]
    [InlineData("/gopro/camera/setting?setting=91&option=2")]
    [InlineData("/gopro/camera/setting?setting=91&setting=92")]
    public async Task UnknownQuery_ShouldNeverBeTreatedAsReadOnly(string path)
    {
        using var handler = FailingHandler(false);
        using var connection = new HttpConnection("http://camera.invalid/", new HttpClient(handler));
        Func<Task> send = async () => await connection.GetAsync(path);

        await send.Should().ThrowAsync<HttpRequestException>();
        handler.SendCount.Should().Be(1);
    }

    private static MockHttpMessageHandler FailingHandler(bool transportFailure) =>
        new(() => transportFailure
            ? throw new HttpRequestException("Connection lost after request was sent.")
            : new HttpResponseMessage(HttpStatusCode.InternalServerError) { Content = new StringContent("Error") });

    [Fact]
    public async Task GetAsync_ShouldRetainForbiddenResponseBodyWithoutRetrying()
    {
        const string body = "{\"error\":3,\"supported_options\":[]}";
        var baseUrl = "http://192.168.1.100:8080/";
        using var handler = new MockHttpMessageHandler(() => new HttpResponseMessage
        {
            StatusCode = HttpStatusCode.Forbidden,
            Content = new StringContent(body)
        });
        var client = new HttpClient(handler) { BaseAddress = new Uri(baseUrl) };
        var connection = new HttpConnection(baseUrl, client);

        Func<Task> act = async () => await connection.GetAsync("setting");

        var error = await act.Should().ThrowAsync<HttpResponseException>();
        error.Which.ResponseStatusCode.Should().Be(HttpStatusCode.Forbidden);
        error.Which.ResponseBody.Should().Be(body);
        handler.SendCount.Should().Be(1);
    }

    [Fact]
    public async Task GetAsync_WithCancellationToken_ShouldCancelPendingHttpRequest()
    {
        using var cancellation = new CancellationTokenSource();
        var baseUrl = "http://192.168.1.100:8080/";
        using var handler = new CancellationHttpMessageHandler();
        var client = new HttpClient(handler) { BaseAddress = new Uri(baseUrl) };
        var connection = new HttpConnection(baseUrl, client);

        var request = connection.GetAsync("setting", cancellation.Token);
        await handler.RequestStarted.Task.WaitAsync(TimeSpan.FromSeconds(5));
        cancellation.Cancel();
        Func<Task> act = async () => await request;

        await act.Should().ThrowAsync<OperationCanceledException>();
        handler.CancellationObserved.Should().BeTrue();
    }
}

public class MockHttpMessageHandler : HttpMessageHandler
{
    private readonly Func<HttpResponseMessage> _responseFactory;
    public int SendCount { get; private set; }
    public MockHttpMessageHandler(HttpResponseMessage response) => _responseFactory = () => response;
    public MockHttpMessageHandler(Func<HttpResponseMessage> responseFactory) => _responseFactory = responseFactory;

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        SendCount++;
        return Task.FromResult(_responseFactory());
    }
}

public class CancellationHttpMessageHandler : HttpMessageHandler
{
    public TaskCompletionSource RequestStarted { get; } =
        new(TaskCreationOptions.RunContinuationsAsynchronously);
    public bool CancellationObserved { get; private set; }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        RequestStarted.TrySetResult();
        try
        {
            await Task.Delay(Timeout.Infinite, cancellationToken);
            throw new InvalidOperationException("The HTTP request was expected to be cancelled.");
        }
        catch (OperationCanceledException)
        {
            CancellationObserved = cancellationToken.IsCancellationRequested;
            throw;
        }
    }
}
