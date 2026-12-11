namespace EternalWar.Contracts;

public sealed record AdjustCounterCommand(int IssuerCountryId, long Delta) : ICommand;
