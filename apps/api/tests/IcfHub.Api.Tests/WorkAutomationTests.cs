using IcfHub.Api;

namespace IcfHub.Api.Tests;

public sealed class WorkAutomationTests
{
    [Fact]
    public void Blueprint_requires_a_title_and_valid_tasks()
    {
        Assert.False(WorkAutomationService.Valid(new BlueprintDefinition("Projeto",[])));
        Assert.False(WorkAutomationService.Valid(new BlueprintDefinition("Projeto",[new("Tarefa","invalid")])));
        Assert.True(WorkAutomationService.Valid(new BlueprintDefinition("Projeto",[new("Tarefa","normal")])));
    }

    [Fact]
    public void Daily_schedule_resolves_dst_gaps_and_ambiguous_times()
    {
        var zone=WorkAutomationService.Zone("America/New_York")!;
        Assert.Equal(new DateTimeOffset(2026,3,8,7,0,0,TimeSpan.Zero),
            WorkAutomationService.Due(new DateOnly(2026,3,8),new TimeOnly(2,30),zone));
        Assert.Equal(new DateTimeOffset(2026,11,1,5,30,0,TimeSpan.Zero),
            WorkAutomationService.Due(new DateOnly(2026,11,1),new TimeOnly(1,30),zone));
    }
}
