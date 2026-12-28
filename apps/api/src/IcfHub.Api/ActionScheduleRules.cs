namespace IcfHub.Api;

// Regra operacional provisória do MVP. A janela será validada com a iLimit.
public static class ActionScheduleRules
{
    public const string Version = "mvp-schedule-v1";
    public static string Evaluate(string status, DateTimeOffset? dueAt, DateTimeOffset now)
    {
        if (status is not ("active" or "in_progress") || dueAt is null) return "none";
        if (dueAt.Value < now) return "overdue";
        if (status == "active" && dueAt.Value <= now.AddDays(3)) return "at_risk";
        return "none";
    }
}
