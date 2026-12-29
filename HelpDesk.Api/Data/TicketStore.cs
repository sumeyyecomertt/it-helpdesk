using HelpDesk.Core.Tickets;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Api.Data;

// IHD-50: replaces InMemoryTicketStore. Tickets are saved in the database.
public sealed class TicketStore
{
    private readonly HelpDeskDbContext _db;
    private readonly TimeProvider _clock;

    // SR-32: every ticket read through the store uses the application clock (see Ticket.UseClock).
    public TicketStore(HelpDeskDbContext db, TimeProvider clock)
    {
        _db = db;
        _clock = clock;
    }

    public int Add(Ticket ticket)
    {
        _db.Tickets.Add(ticket);
        _db.SaveChanges();
        return IdOf(ticket);
    }

    public Ticket? Find(int id)
    {
        var ticket = _db.Tickets.Find(id);
        ticket?.UseClock(_clock);
        return ticket;
    }

    // IHD-58 / SR-10: the tickets reported by one requester, oldest first.
    public IReadOnlyList<(int Id, Ticket Ticket)> ListByRequester(string requester) =>
        WithIds(_db.Tickets.Where(t => t.Requester == requester));

    // IHD-58 / SR-15: the tickets held by one IT staff member, oldest first.
    public IReadOnlyList<(int Id, Ticket Ticket)> ListByHolder(string holder) =>
        WithIds(_db.Tickets.Where(t => t.AssignedTechnician == holder));

    // IHD-73 / SR-33: every ticket, oldest first, for the dashboard.
    public IReadOnlyList<(int Id, Ticket Ticket)> ListAll() => WithIds(_db.Tickets);

    
    // IHD-70 fix / SR-27: the tickets with one status, oldest first.
    public IReadOnlyList<(int Id, Ticket Ticket)> ListByStatus(TicketStatus status) =>
        WithIds(_db.Tickets.Where(t => t.Status == status));

    // Saves changes made by the Core rules. Call it only after a rule has succeeded,
    // so a rejected change is never written to the database.
    public void Save() => _db.SaveChanges();

    public int IdOf(Ticket ticket) => _db.Entry(ticket).Property<int>("Id").CurrentValue;

    private IReadOnlyList<(int Id, Ticket Ticket)> WithIds(IQueryable<Ticket> tickets) =>
        tickets
            .OrderBy(t => EF.Property<int>(t, "Id"))
            .AsEnumerable()
            .Select(t =>
            {
                t.UseClock(_clock);
                return (IdOf(t), t);
            })
            .ToList();
}
