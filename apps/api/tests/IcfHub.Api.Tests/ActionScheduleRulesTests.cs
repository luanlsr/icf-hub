using IcfHub.Api;
using Xunit;

namespace IcfHub.Api.Tests;

public sealed class ActionScheduleRulesTests
{
    [Fact]
    public void Evaluates_deadlines_without_changing_work_status()
    {
        var now = new DateTimeOffset(2026, 12, 30, 12, 0, 0, TimeSpan.Zero);
        Assert.Equal("overdue", ActionScheduleRules.Evaluate("active", now.AddSeconds(-1), now));
        Assert.Equal("overdue", ActionScheduleRules.Evaluate("in_progress", now.AddSeconds(-1), now));
        Assert.Equal("at_risk", ActionScheduleRules.Evaluate("active", now.AddDays(3), now));
        Assert.Equal("none", ActionScheduleRules.Evaluate("active", now.AddDays(3).AddSeconds(1), now));
        Assert.Equal("none", ActionScheduleRules.Evaluate("in_progress", now.AddDays(1), now));
        Assert.Equal("none", ActionScheduleRules.Evaluate("completed", now.AddDays(-1), now));
        Assert.Equal("none", ActionScheduleRules.Evaluate("draft", now.AddDays(-1), now));
        Assert.Equal("none", ActionScheduleRules.Evaluate("active", null, now));
    }
}
