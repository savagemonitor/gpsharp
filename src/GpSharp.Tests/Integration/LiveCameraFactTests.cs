using FluentAssertions;
using Xunit;

namespace GpSharp.Tests.Integration;

public class LiveCameraFactTests
{
    [Theory]
    [InlineData(null, "camera", "192.0.2.1", "8080")]
    [InlineData("1", null, "192.0.2.1", "8080")]
    [InlineData("1", "camera", null, "8080")]
    [InlineData("1", "camera", "192.0.2.1", "invalid")]
    public void LiveCameraTest_RequiresOptInAndExplicitTarget(string? enabled, string? name, string? address, string? port)
    {
        LiveCameraFactAttribute.GetSkipReason(enabled, name, address, port).Should().NotBeNullOrEmpty();
    }

    [Fact]
    public void LiveCameraTest_AllowsExplicitOptInAndTarget()
    {
        LiveCameraFactAttribute.GetSkipReason("1", "camera", "192.0.2.1", "8080").Should().BeNull();
    }
}
