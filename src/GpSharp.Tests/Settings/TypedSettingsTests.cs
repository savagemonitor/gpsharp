namespace GpSharp.Tests.Settings;

using System;
using System.Collections.Generic;
using System.Net;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using GpSharp.Data;
using GpSharp.GoPro.Connectors;
using GpSharp.GoPro.Settings;
using GpSharp.GoPro.Settings.Options;
using Moq;
using Xunit;

public class TypedSettingsTests
{
    [Fact]
    public async Task TypedSetting_ReadsAndWritesWireIntegers()
    {
        var connection = new Mock<IHttpConnection>();
        connection.Setup(c => c.GetAsync("/gopro/camera/setting?setting=2", It.IsAny<CancellationToken>()))
            .ReturnsAsync("{\"option\":9}");
        connection.Setup(c => c.GetAsync("/gopro/camera/setting?setting=2&option=1", It.IsAny<CancellationToken>()))
            .ReturnsAsync("{}");
        var setting = new SettingsContainer(connection.Object).GetSetting<VideoResolution>();

        var read = await setting.GetValueAsync();
        var write = await setting.SetValueAsync(VideoResolution.NUM_4K);

        read.IsSuccess.Should().BeTrue();
        read.Value.Should().Be(VideoResolution.NUM_1080);
        write.IsSuccess.Should().BeTrue();
        connection.Verify(c => c.GetAsync("/gopro/camera/setting?setting=2&option=1", It.IsAny<CancellationToken>()), Times.Once);
        JsonSerializer.Serialize(VideoResolution.NUM_1080).Should().Be("9");
    }

    [Fact]
    public async Task TypedSetting_RejectsUnknownValuesAndUnregisteredTypes()
    {
        var connection = new Mock<IHttpConnection>();
        connection.Setup(c => c.GetAsync("/gopro/camera/setting?setting=2", It.IsAny<CancellationToken>()))
            .ReturnsAsync("{\"option\":999}");
        var container = new SettingsContainer(connection.Object);
        var setting = container.GetSetting<VideoResolution>();

        (await setting.GetValueAsync()).IsSuccess.Should().BeFalse();
        (await setting.SetValueAsync((VideoResolution)999)).IsSuccess.Should().BeFalse();
        connection.Verify(c => c.GetAsync(It.Is<string>(path => path.Contains("&option=")), It.IsAny<CancellationToken>()), Times.Never);
        Action unknown = () => container.GetSetting<Unregistered>();
        unknown.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Metadata_MapsSettingEnumsAndRejectsUnknownRawOptions()
    {
        var metadata = OpenGoProProtocolCatalog.GetSetting(2)!;
        using var known = JsonDocument.Parse("9");
        using var unknown = JsonDocument.Parse("999");
        metadata.ClrType.Should().Be(typeof(VideoResolution));
        metadata.TryGetTypedValue(known.RootElement, out var value).Should().BeTrue();
        value.Should().Be(VideoResolution.NUM_1080);
        metadata.TryGetTypedValue(unknown.RootElement, out value).Should().BeFalse();
        value.Should().BeNull();
        ((int)NightlapseRate.NUM_60_MINUTES).Should().Be(3600);
        ((int)EasyModeSpeed.NUM_100_4X_SUPER_SLO_MO_SPEED_2_7K_4_3_V2_).Should().Be(159);
    }

    [Fact]
    public async Task RuntimeEnumSetting_ValidatesTypesAndPropagatesCameraRejections()
    {
        var connection = new Mock<IHttpConnection>();
        connection.Setup(c => c.GetAsync("/gopro/camera/setting?setting=2", It.IsAny<CancellationToken>()))
            .ReturnsAsync("{\"option\":9}");
        connection.Setup(c => c.GetAsync("/gopro/camera/setting?setting=2&option=9", It.IsAny<CancellationToken>()))
            .ThrowsAsync(new HttpResponseException(HttpStatusCode.Forbidden,
                "{\"error\":3,\"setting_id\":2,\"option_id\":9,\"supported_options\":[{\"id\":1,\"display_name\":\"4K\"}]}"));
        var container = new SettingsContainer(connection.Object);
        var setting = container.GetEnumSetting(2);

        setting.EnumType.Should().Be(typeof(VideoResolution));
        (await setting.GetValueAsync()).Value.Should().Be(VideoResolution.NUM_1080);
        (await setting.SetValueAsync(VideoResolution.NUM_1080)).Error.Should().BeOfType<SettingRejectedException>();
        (await setting.SetValueAsync(FramesPerSecond.NUM_30_0)).Error.Should().BeOfType<ArgumentException>();
        (await setting.SetValueAsync((VideoResolution)999)).Error.Should().BeOfType<ArgumentOutOfRangeException>();
        Action scalar = () => container.GetEnumSetting(88);
        Action unknown = () => container.GetEnumSetting(999);
        scalar.Should().Throw<ArgumentException>();
        unknown.Should().Throw<ArgumentException>();
    }

    [Fact]
    public async Task EveryPublishedEnumOption_WritesItsProtocolInteger()
    {
        int[] ids =
        [
            2, 3, 5, 30, 32, 43, 59, 83, 91, 108, 121, 122, 123, 125, 128, 134, 135,
            150, 151, 156, 157, 162, 167, 171, 172, 173, 175, 176, 177, 178, 179, 180,
            182, 183, 184, 186, 187, 189, 190, 191, 192, 193, 194, 196, 216, 219, 223,
            227, 232, 233, 234, 236, 237,
        ];
        var requests = new List<string>();
        var connection = new Mock<IHttpConnection>();
        connection.Setup(c => c.GetAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .Callback<string, CancellationToken>((path, _) => requests.Add(path))
            .ReturnsAsync("{}");
        var settings = new SettingsContainer(connection.Object);
        foreach (var id in ids)
        {
            var metadata = OpenGoProProtocolCatalog.GetSetting(id)!;
            var setting = settings.GetEnumSetting(id);
            foreach (var option in metadata.Options)
            {
                var value = (Enum)Enum.Parse(setting.EnumType, option.Name);
                var result = await setting.SetValueAsync(value);
                result.IsSuccess.Should().BeTrue();
                requests[^1].Should().Be($"/gopro/camera/setting?setting={id}&option={option.Value}");
            }
        }

        requests.Should().HaveCount(422);
    }

    private enum Unregistered { Value }
}
