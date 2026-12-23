using HelpDesk.Api.Auth;
using HelpDesk.Core.Tickets;
using HelpDesk.Core.Users;

namespace HelpDesk.Api.Data;

// IHD-50: synthetic tickets for local runs and demos. No real personal data.
// Every ticket is moved to its status through the Core rules, so the seed follows the same rules as the API.
// IHD-72: synthetic users for the three roles (SR-03). They share the demo password from the
// configuration (Seed:DemoPassword); it is not a real password. Without it no users are added.
public static class SeedData
{
    public const string RequesterName = "requester";
    public const string StaffOneName = "staff1";
    public const string StaffTwoName = "staff2";
    public const string ManagerName = "manager";

    public static void Seed(HelpDeskDbContext db, TimeProvider clock, AccountService accounts, string? demoPassword)
    {
        var requester = EmailOf(RequesterName, accounts);
        var staffOne = EmailOf(StaffOneName, accounts);
        var staffTwo = EmailOf(StaffTwoName, accounts);

        if (!db.Users.Any() && !string.IsNullOrEmpty(demoPassword))
        {
            accounts.Create(requester, demoPassword, "Demo Requester", UserRole.Requester);
            accounts.Create(staffOne, demoPassword, "Demo IT Staff 1", UserRole.Technician);
            accounts.Create(staffTwo, demoPassword, "Demo IT Staff 2", UserRole.Technician);
            accounts.Create(EmailOf(ManagerName, accounts), demoPassword, "Demo IT Manager", UserRole.ITManager);
        }

        if (db.Tickets.Any())
        {
            return;
        }

        var newTicket = new Ticket(clock, "Barcode scanner does not turn on", "Warehouse 2", requester);

        var assigned = new Ticket(clock, "Printer not working", "Head office, room 101", requester);
        assigned.Assign(staffOne);

        var inProgress = new Ticket(clock, "No network connection on the packing PC", "Warehouse 1", requester);
        inProgress.Take(staffTwo, UserRole.Technician);

        var resolved = new Ticket(clock, "Password reset for the stock system", "Head office", requester);
        resolved.Take(staffOne, UserRole.Technician);
        resolved.ChangeStatus(TicketStatus.Resolved, staffOne, UserRole.Technician);

        var closed = new Ticket(clock, "Label printer out of ribbon", "Warehouse 1", requester);
        closed.Take(staffTwo, UserRole.Technician);
        closed.ChangeStatus(TicketStatus.Resolved, staffTwo, UserRole.Technician);
        closed.Close();

        db.Tickets.AddRange(newTicket, assigned, inProgress, resolved, closed);
        db.SaveChanges();
    }

    private static string EmailOf(string name, AccountService accounts) => $"{name}@{accounts.CompanyDomain}";
}
