using System.Collections.Concurrent;
using HelpDesk.Core.Tickets;

namespace HelpDesk.Api.Tickets;

public sealed class InMemoryTicketStore
{
    private readonly ConcurrentDictionary<int, Ticket> _tickets = new();
    private int _nextId;

    public int Add(Ticket ticket)
    {
        var id = Interlocked.Increment(ref _nextId);
        _tickets[id] = ticket;
        return id;
    }

    public bool TryGet(int id, out Ticket? ticket) => _tickets.TryGetValue(id, out ticket);
}
