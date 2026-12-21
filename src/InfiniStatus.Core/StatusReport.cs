namespace InfiniStatus.Core;

public static class StatusReport
{
    public static string Summarize(IReadOnlyCollection<ServiceStatus> statuses)
    {
        var total = statuses.Count;
        if (total == 0)
        {
            return "no services";
        }

        var healthy = 0;
        var down = new List<string>();
        foreach (var status in statuses)
        {
            if (status.Healthy)
            {
                healthy++;
            }
            else
            {
                down.Add(status.Name);
            }
        }

        if (down.Count == 0)
        {
            return $"all {total} healthy";
        }

        return $"{healthy}/{total} healthy, down: {string.Join(", ", down)}";
    }
}
