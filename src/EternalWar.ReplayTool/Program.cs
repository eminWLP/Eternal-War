using System;
using EternalWar.Core.Sim;

int ticks = 8760;
if (args.Length > 0 && !int.TryParse(args[0], out ticks))
{
    Console.Error.WriteLine("usage: EternalWar.ReplayTool [tickCount]");
    return 1;
}

const ulong seed = 12345UL;
Simulation simulation = new(seed, dataHash: 0UL);
simulation.RunTicks(ticks);
ulong finalHash = simulation.Checkpoints.Count == 0
    ? simulation.HashState(simulation.TickIndex - 1)
    : simulation.Checkpoints[simulation.Checkpoints.Count - 1].Hash;
Console.WriteLine("ticks=" + ticks.ToString(System.Globalization.CultureInfo.InvariantCulture));
Console.WriteLine("checkpoints=" + simulation.Checkpoints.Count.ToString(System.Globalization.CultureInfo.InvariantCulture));
Console.WriteLine("final=" + finalHash.ToString("x16", System.Globalization.CultureInfo.InvariantCulture));
return 0;
