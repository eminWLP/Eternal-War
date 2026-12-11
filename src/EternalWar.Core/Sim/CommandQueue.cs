using System;
using System.Collections.Generic;
using EternalWar.Contracts;

namespace EternalWar.Core.Sim;

public sealed class CommandQueue
{
    private readonly List<QueuedCommand> _pending = new();
    private int _nextSequence;

    public IReadOnlyList<QueuedCommand> Pending => _pending;

    public int Enqueue(ICommand command, long tickIndex)
    {
        int sequence = _nextSequence;
        _nextSequence++;
        _pending.Add(new QueuedCommand(tickIndex, sequence, command));
        return sequence;
    }

    public void SortPending()
    {
        _pending.Sort(static (left, right) =>
        {
            int tick = left.TickIndex.CompareTo(right.TickIndex);
            if (tick != 0)
            {
                return tick;
            }

            int issuer = left.Command.IssuerCountryId.CompareTo(right.Command.IssuerCountryId);
            if (issuer != 0)
            {
                return issuer;
            }

            return left.SequenceNumber.CompareTo(right.SequenceNumber);
        });
    }

    public List<QueuedCommand> TakeTick(long tickIndex)
    {
        SortPending();
        List<QueuedCommand> taken = new();
        int index = 0;
        while (index < _pending.Count && _pending[index].TickIndex < tickIndex)
        {
            index++;
        }

        while (index < _pending.Count && _pending[index].TickIndex == tickIndex)
        {
            taken.Add(_pending[index]);
            index++;
        }

        if (taken.Count > 0)
        {
            _pending.RemoveRange(index - taken.Count, taken.Count);
        }

        return taken;
    }
}
