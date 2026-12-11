namespace EternalWar.Core.Sim;

public readonly record struct CommandRejection(long TickIndex, int IssuerCountryId, int SequenceNumber, string Reason);
