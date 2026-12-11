using System;
using System.Collections.Generic;
using EternalWar.Contracts;
using EternalWar.Contracts.Rendering;
using EternalWar.Core.Hash;

namespace EternalWar.Core.Sim;

public sealed class Simulation : ISnapshotReader
{
    public const int DefaultCheckpointEveryTicks = 24;
    public const string RejectedPastTick = "tick-already-passed";
    public const string RejectedIssuer = "issuer-negative";

    private readonly List<ISubsystem> _subsystems = new();
    private readonly List<(long Tick, ulong Hash)> _checkpoints = new();
    private readonly List<int> _appliedSequences = new();
    private readonly List<CommandRejection> _rejections = new();
    private readonly UnitRenderRecord[] _units = [];
    private readonly ushort[] _provinceOwners = [];

    public Simulation(ulong masterSeed, ulong dataHash, int checkpointEveryTicks = DefaultCheckpointEveryTicks)
    {
        if (checkpointEveryTicks <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(checkpointEveryTicks));
        }

        MasterSeed = masterSeed;
        DataHash = dataHash;
        CheckpointEveryTicks = checkpointEveryTicks;
        Queue = new CommandQueue();
        Counter = new CounterSubsystem(masterSeed);
        _subsystems.Add(Counter);
    }

    public ulong MasterSeed { get; }

    public ulong DataHash { get; }

    public int CheckpointEveryTicks { get; }

    public long TickIndex { get; private set; }

    public CommandQueue Queue { get; }

    public CounterSubsystem Counter { get; }

    public IReadOnlyList<(long Tick, ulong Hash)> Checkpoints => _checkpoints;

    public IReadOnlyList<int> AppliedSequences => _appliedSequences;

    public IReadOnlyList<CommandRejection> Rejections => _rejections;

    public ulong CurrentTick { get; private set; }

    public int Enqueue(ICommand command, long tickIndex)
    {
        int sequence = Queue.Enqueue(command, tickIndex);
        if (command.IssuerCountryId < 0)
        {
            _rejections.Add(new CommandRejection(tickIndex, command.IssuerCountryId, sequence, RejectedIssuer));
        }
        else if (tickIndex < TickIndex)
        {
            _rejections.Add(new CommandRejection(tickIndex, command.IssuerCountryId, sequence, RejectedPastTick));
        }

        return sequence;
    }

    public void Tick()
    {
        long tick = TickIndex;
        List<QueuedCommand> commands = Queue.TakeTick(tick);
        for (int i = 0; i < commands.Count; i++)
        {
            QueuedCommand queued = commands[i];
            if (IsRejected(queued.SequenceNumber))
            {
                continue;
            }

            Apply(queued.Command);
            _appliedSequences.Add(queued.SequenceNumber);
        }

        for (int i = 0; i < _subsystems.Count; i++)
        {
            _subsystems[i].Update(this);
        }

        CurrentTick = (ulong)tick;
        if ((tick + 1) % CheckpointEveryTicks == 0)
        {
            _checkpoints.Add((tick, HashState(tick)));
        }

        TickIndex = tick + 1;
    }

    public void RunTicks(int count)
    {
        for (int i = 0; i < count; i++)
        {
            Tick();
        }
    }

    public ulong HashState(long tick)
    {
        Fnv1a64 hash = new();
        hash.AddInt64(tick);
        hash.AddUInt64(MasterSeed);
        hash.AddUInt64(DataHash);
        for (int i = 0; i < _subsystems.Count; i++)
        {
            _subsystems[i].WriteState(this, ref hash);
        }

        return hash.Finish();
    }

    public ReadOnlySpan<UnitRenderRecord> GetUnitRenderSpan() => _units;

    public ReadOnlySpan<ushort> GetProvinceOwnerSpan() => _provinceOwners;

    private bool IsRejected(int sequence)
    {
        for (int i = 0; i < _rejections.Count; i++)
        {
            if (_rejections[i].SequenceNumber == sequence)
            {
                return true;
            }
        }

        return false;
    }

    private void Apply(ICommand command)
    {
        if (command is AdjustCounterCommand adjust)
        {
            Counter.AddDelta(adjust.Delta);
        }
    }
}
