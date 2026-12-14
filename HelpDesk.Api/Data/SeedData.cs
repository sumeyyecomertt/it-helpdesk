using HelpDesk.Core.Tickets;

namespace HelpDesk.Api.Data;

// IHD-50: synthetic tickets for local runs and demos. No real personal data.
// Every ticket is moved to its status through the Core rules, so the seed follows the same rules as the API.
public static class SeedData
{
    public static void Seed(HelpDeskDbContext db, TimeProvider clock)
    {
        if (db.Tickets.Any())
        {
            return;
        }

        var newTicket = new Ticket(clock, "Barcode scanner does not turn on", "Warehouse 2");

        var assigned = new Ticket(clock, "Printer not working", "Head office, room 101");
        assigned.Assign("Selin");

        var inProgress = new Ticket(clock, "No network connection on the packing PC", "Warehouse 1");
        inProgress.Assign("Okan");
        inProgress.StartWork("Okan");

        var resolved = new Ticket(clock, "Password reset for the stock system", "Head office");
        resolved.Assign("Selin");
        resolved.StartWork("Selin");
        resolved.ChangeStatus(TicketStatus.Resolved);

        var closed = new Ticket(clock, "Label printer out of ribbon", "Warehouse 1");
        closed.Assign("Okan");
        closed.StartWork("Okan");
        closed.ChangeStatus(TicketStatus.Resolved);
        closed.Close();

        db.Tickets.AddRange(newTicket, assigned, inProgress, resolved, closed);
        db.SaveChanges();
    }
}
