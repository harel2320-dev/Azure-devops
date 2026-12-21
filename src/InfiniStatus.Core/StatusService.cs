namespace InfiniStatus.Core;

public sealed record ServiceStatus(string Name, bool Healthy);

public static class StatusService
{
    public static ServiceStatus Check(string name, bool healthy) => new(name, healthy);

    public static string Describe(ServiceStatus status) =>
        status.Healthy ? $"{status.Name}: OK" : $"{status.Name}: DOWN";
}
