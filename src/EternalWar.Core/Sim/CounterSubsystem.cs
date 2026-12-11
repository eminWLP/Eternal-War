using EternalWar.Core.Hash;
using EternalWar.Core.Rng;

namespace EternalWar.Core.Sim;

public sealed class CounterSubsystem : ISubsystem
{
    private Xoshiro256StarStar _rng;

    public CounterSubsystem(ulong masterSeed)
    {
        _rng = Xoshiro256StarStar.CreateStream(masterSeed, StreamIds.Counter);
    }

    public string Name => "counter";

    public long Counter { get; private set; }

    public ulong LastDraw { get; private set; }

    public void AddDelta(long delta)
    {
        Counter += delta;
    }

    public void Update(Simulation simulation)
    {
        LastDraw = _rng.Next();
        Counter += (long)LastDraw;
    }

    public void WriteState(Simulation simulation, ref Fnv1a64 hash)
    {
        hash.AddString(Name);
        hash.AddInt64(Counter);
        hash.AddUInt64(LastDraw);
    }
}
