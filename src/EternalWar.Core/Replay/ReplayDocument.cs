using System.Collections.Generic;

namespace EternalWar.Core.Replay;

public sealed class ReplayCommand
{
    public long Tick { get; set; }
    public int Issuer { get; set; }
    public int Sequence { get; set; }
    public string Kind { get; set; } = "";
    public long Delta { get; set; }
}

public sealed class ReplayCheckpoint
{
    public long Tick { get; set; }
    public ulong Hash { get; set; }
}

public sealed class ReplayDocument
{
    public const int CurrentFormatVersion = 1;

    public int FormatVersion { get; set; } = CurrentFormatVersion;
    public ulong MasterSeed { get; set; }
    public ulong DataHash { get; set; }
    public int CheckpointEveryTicks { get; set; }
    public List<ReplayCommand> Commands { get; } = new();
    public List<ReplayCheckpoint> Checkpoints { get; } = new();
}
