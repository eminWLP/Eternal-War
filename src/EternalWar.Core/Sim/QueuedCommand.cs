using EternalWar.Contracts;

namespace EternalWar.Core.Sim;

public readonly record struct QueuedCommand(long TickIndex, int SequenceNumber, ICommand Command);
