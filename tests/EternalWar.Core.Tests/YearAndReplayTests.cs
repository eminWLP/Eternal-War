using System.Collections.Generic;
using EternalWar.Contracts;
using EternalWar.Core.Replay;
using EternalWar.Core.Sim;
using Xunit;

namespace EternalWar.Core.Tests;

public sealed class YearAndReplayTests
{
    [Fact]
    public void One_game_year_matches_across_runs_and_changes_with_seed_or_commands()
    {
        List<(long Tick, ulong Hash)> left = Run(12_345UL, withCommand: false);
        List<(long Tick, ulong Hash)> right = Run(12_345UL, withCommand: false);
        List<(long Tick, ulong Hash)> otherSeed = Run(99UL, withCommand: false);
        List<(long Tick, ulong Hash)> withCommand = Run(12_345UL, withCommand: true);

        Assert.Equal(365, left.Count);
        Assert.Equal(8759L, left[left.Count - 1].Tick);
        Assert.Equal(left, right);
        Assert.NotEqual(left[left.Count - 1].Hash, otherSeed[otherSeed.Count - 1].Hash);
        Assert.NotEqual(left[left.Count - 1].Hash, withCommand[withCommand.Count - 1].Hash);
    }

    [Fact]
    public void Replay_roundtrip_matches_and_rejects_other_data()
    {
        const ulong dataHash = 0xA1B2UL;
        Simulation simulation = new(12_345UL, dataHash, 24);
        List<ReplayCommand> commands = new()
        {
            new ReplayCommand { Tick = 3, Issuer = 1, Sequence = 0, Kind = "adjust-counter", Delta = 7 },
        };
        simulation.Enqueue(new AdjustCounterCommand(1, 7), 3);
        simulation.RunTicks(48);
        ReplayDocument captured = ReplayPlayer.Capture(simulation, commands);
        string json = ReplayJson.Write(captured);
        ReplayDocument read = ReplayJson.Read(json);

        ReplayResult match = ReplayPlayer.Play(read);
        Assert.Equal(ReplayStatus.Match, match.Status);

        ReplayResult mismatch = ReplayPlayer.PlayWithDataHash(read, actualDataHash: 0xFFFFUL);
        Assert.Equal(ReplayStatus.DataMismatch, mismatch.Status);
    }

    private static List<(long Tick, ulong Hash)> Run(ulong seed, bool withCommand)
    {
        Simulation simulation = new(seed, 0UL, 24);
        if (withCommand)
        {
            simulation.Enqueue(new AdjustCounterCommand(0, 1), 10);
        }

        simulation.RunTicks(8760);
        return new List<(long Tick, ulong Hash)>(simulation.Checkpoints);
    }
}
