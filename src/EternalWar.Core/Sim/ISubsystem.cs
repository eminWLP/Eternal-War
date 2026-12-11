namespace EternalWar.Core.Sim;

public interface ISubsystem
{
    string Name { get; }
    void Update(Simulation simulation);
    void WriteState(Simulation simulation, ref Hash.Fnv1a64 hash);
}
