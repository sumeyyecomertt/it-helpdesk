using HelpDesk.Core.Tickets;

namespace HelpDesk.Core.Dashboard;

// IHD-73 / SR-33, SR-34: the numbers shown on the service dashboard.
public sealed record DashboardSummary(
    int Overdue,
    int Untaken,
    int UntakenUrgent,
    IReadOnlyDictionary<string, int> OpenPerStaff,
    IReadOnlyDictionary<TicketStatus, int> OpenByStatus,
    IReadOnlyDictionary<TicketPriority, int> OpenByPriority,
    IReadOnlyDictionary<TicketType, int> OpenByType,
    int FlaggedForItManager)
{
    public static DashboardSummary From(IEnumerable<Ticket> tickets) =>
        throw new NotImplementedException();
}
