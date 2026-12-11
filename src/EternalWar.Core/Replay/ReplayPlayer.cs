using System;
using EternalWar.Contracts;
using EternalWar.Core.Sim;

namespace EternalWar.Core.Replay;

public enum ReplayStatus
{
    Match = 0,
    DataMismatch = 1,
    CheckpointMismatch = 2,
    UnsupportedVersion = 3,
    UnknownCommand = 4,
}

public readonly record struct ReplayResult(ReplayStatus Status, long Tick, ulong ExpectedHash, ulong ActualHash);

public static class ReplayPlayer
{
    public static ReplayDocument Capture(Simulation simulation, System.Collections.Generic.IReadOnlyList<ReplayCommand> commands)
    {
        ReplayDocument document = new()
        {
            MasterSeed = simulation.MasterSeed,
            DataHash = simulation.DataHash,
            CheckpointEveryTicks = simulation.CheckpointEveryTicks,
        };
        for (int i = 0; i < commands.Count; i++)
        {
            document.Commands.Add(commands[i]);
        }

        for (int i = 0; i < simulation.Checkpoints.Count; i++)
        {
            (long tick, ulong hash) = simulation.Checkpoints[i];
            document.Checkpoints.Add(new ReplayCheckpoint { Tick = tick, Hash = hash });
        }

        return document;
    }

    public static ReplayResult Play(ReplayDocument document)
    {
        if (document.FormatVersion != ReplayDocument.CurrentFormatVersion)
        {
            return new ReplayResult(ReplayStatus.UnsupportedVersion, -1, 0, 0);
        }

        Simulation simulation = new(document.MasterSeed, document.DataHash, document.CheckpointEveryTicks);
        for (int i = 0; i < document.Commands.Count; i++)
        {
            ReplayCommand command = document.Commands[i];
            if (command.Kind != "adjust-counter")
            {
                return new ReplayResult(ReplayStatus.UnknownCommand, command.Tick, 0, 0);
            }

            simulation.Enqueue(new AdjustCounterCommand(command.Issuer, command.Delta), command.Tick);
        }

        long lastTick = 0;
        for (int i = 0; i < document.Checkpoints.Count; i++)
        {
            if (document.Checkpoints[i].Tick + 1 > lastTick)
            {
                lastTick = document.Checkpoints[i].Tick + 1;
            }
        }

        simulation.RunTicks((int)lastTick);
        if (simulation.Checkpoints.Count != document.Checkpoints.Count)
        {
            return new ReplayResult(ReplayStatus.CheckpointMismatch, -1, (ulong)document.Checkpoints.Count, (ulong)simulation.Checkpoints.Count);
        }

        for (int i = 0; i < document.Checkpoints.Count; i++)
        {
            if (simulation.Checkpoints[i].Tick != document.Checkpoints[i].Tick
                || simulation.Checkpoints[i].Hash != document.Checkpoints[i].Hash)
            {
                return new ReplayResult(
                    ReplayStatus.CheckpointMismatch,
                    document.Checkpoints[i].Tick,
                    document.Checkpoints[i].Hash,
                    simulation.Checkpoints[i].Hash);
            }
        }

        return new ReplayResult(ReplayStatus.Match, lastTick - 1, 0, 0);
    }

    public static ReplayResult PlayWithDataHash(ReplayDocument document, ulong actualDataHash)
    {
        if (actualDataHash != document.DataHash)
        {
            return new ReplayResult(ReplayStatus.DataMismatch, -1, document.DataHash, actualDataHash);
        }

        return Play(document);
    }
}
