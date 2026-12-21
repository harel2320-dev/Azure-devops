using InfiniStatus.Core;

namespace InfiniStatus.Tests;

public class StatusServiceTests
{
    [Fact]
    public void Describe_Healthy_ReturnsOk()
    {
        var status = StatusService.Check("svc", true);
        Assert.Equal("svc: OK", StatusService.Describe(status));
    }

    [Fact]
    public void Describe_Unhealthy_ReturnsDown()
    {
        var status = StatusService.Check("svc", false);
        Assert.Equal("svc: DOWN", StatusService.Describe(status));
    }
}
