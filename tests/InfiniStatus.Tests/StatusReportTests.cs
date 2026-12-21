using InfiniStatus.Core;

namespace InfiniStatus.Tests;

public class StatusReportTests
{
    [Fact]
    public void Summarize_Empty() =>
        Assert.Equal("no services", StatusReport.Summarize([]));

    [Fact]
    public void Summarize_AllHealthy() =>
        Assert.Equal("all 1 healthy", StatusReport.Summarize([new("api", true)]));

    [Fact]
    public void Summarize_SomeDown() =>
        Assert.Equal("1/2 healthy, down: db",
            StatusReport.Summarize([new("api", true), new("db", false)]));
}
