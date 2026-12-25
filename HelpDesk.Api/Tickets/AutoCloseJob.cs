using HelpDesk.Api.Data;
using HelpDesk.Core.Tickets;

namespace HelpDesk.Api.Tickets;

// IHD-70 fix / SR-27: one run of automatic closing. Every Resolved ticket whose closing
// period has passed is closed, using the application clock (SR-32), and saved.
public sealed class AutoCloseJob
{
    private readonly TicketStore _store;
    private readonly TimeProvider _clock;

    public AutoCloseJob(TicketStore store, TimeProvider clock)
    {
        _store = store;
        _clock = clock;
    }

    public int Run()
    {
        var now = _clock.GetUtcNow();
        var closed = 0;

        foreach (var (_, ticket) in _store.ListByStatus(TicketStatus.Resolved))
        {
            if (ticket.CloseAutomaticallyIfDue(now))
            {
                closed++;
            }
        }

        if (closed > 0)
        {
            _store.Save();
        }

        return closed;
    }
}