using EternalWar.Contracts;
using EternalWar.Core.Sim;
using Xunit;

namespace EternalWar.Core.Tests;

public sealed class CommandQueueTests
{
    [Fact]
    public void Commands_apply_in_tick_issuer_sequence_order()
    {
        Simulation simulation = new(1UL, 0UL, checkpointEveryTicks: 10);
        int seqLateIssuer = simulation.Enqueue(new AdjustCounterCommand(2, 1), 5);
        int seqLowIssuerSecond = simulation.Enqueue(new AdjustCounterCommand(1, 10), 5);
        int seqLowIssuerFirst = simulation.Enqueue(new AdjustCounterCommand(1, 100), 5);
        int seqEarlierTick = simulation.Enqueue(new AdjustCounterCommand(9, 1000), 4);

        simulation.RunTicks(6);

        Assert.Equal(
            new[] { seqEarlierTick, seqLowIssuerSecond, seqLowIssuerFirst, seqLateIssuer },
            simulation.AppliedSequences);
    }

    [Fact]
    public void Negative_issuer_and_past_tick_are_rejected_without_throwing()
    {
        Simulation simulation = new(1UL, 0UL, checkpointEveryTicks: 10);
        simulation.RunTicks(2);
        int past = simulation.Enqueue(new AdjustCounterCommand(1, 5), 0);
        int negative = simulation.Enqueue(new AdjustCounterCommand(-1, 5), 3);
        simulation.RunTicks(2);

        Assert.DoesNotContain(past, simulation.AppliedSequences);
        Assert.DoesNotContain(negative, simulation.AppliedSequences);
        Assert.Contains(simulation.Rejections, rejection => rejection.Reason == Simulation.RejectedPastTick);
        Assert.Contains(simulation.Rejections, rejection => rejection.Reason == Simulation.RejectedIssuer);
    }
}
