namespace EternalWar.Core.Sim;

public static class SimulationSchedule
{
    // One constant list. Appending a subsystem changes every replay (ARCHITECTURE section 3).
    public static readonly string[] Order =
    [
        "counter",
    ];
}
