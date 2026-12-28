using IcfHub.Api;
using Xunit;

namespace IcfHub.Api.Tests;

public sealed class CoachContractTests
{
    [Fact]
    public void Insufficient_coverage_does_not_generate_a_goal()
    {
        var dimension = Guid.NewGuid();
        var source = new CoachSource(Guid.NewGuid(), Guid.NewGuid(), new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31), 1, dimension);
        var result = CoachContract.Describe(source, [new CoachDimension(dimension, "Dimensão fictícia", "partial", 3, 2, 1)]);
        Assert.Null(result.Suggestion);
        Assert.Equal(2, result.Limitations.Count);
        var covered = CoachContract.Describe(source, [new CoachDimension(dimension, "Dimensão fictícia", "covered", 3, 3, 0)]);
        Assert.Equal(dimension, covered.Suggestion!.DimensionId);
    }
}
