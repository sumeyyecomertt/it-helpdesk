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
    // SR-35, SR-46: from creation to Closed, without On Hold time; null when nothing is closed.
    public TimeSpan? AverageResolutionTime { get; init; }

    public static DashboardSummary From(IEnumerable<Ticket> tickets, DateTimeOffset? now = null)
    {
        var all = tickets.ToList();
        var open = all.Where(t => t.Status != TicketStatus.Closed).ToList();
        var untaken = open
            .Where(t => t.Status == TicketStatus.New && t.AssignedTechnician is null)
            .ToList();

        return new DashboardSummary(
            Overdue: open.Count(t => now is { } moment ? t.IsOverdue(moment) : t.IsOverdue()),
            Untaken: untaken.Count,
            UntakenUrgent: untaken.Count(t => t.Priority == TicketPriority.Urgent),
            OpenPerStaff: CountBy(open.Where(t => t.AssignedTechnician is not null), t => t.AssignedTechnician!),
            OpenByStatus: CountBy(open, t => t.Status),
            OpenByPriority: CountBy(open, t => t.Priority),
            OpenByType: CountBy(open.Where(t => t.Type is not null), t => t.Type!.Value),
            FlaggedForItManager: open.Count(t => t.FlaggedForItManager))
        {
            AverageResolutionTime = AverageOf(all)
        };
    }

    private static TimeSpan? AverageOf(IEnumerable<Ticket> tickets)
    {
        var seconds = tickets
            .Where(t => t.Status == TicketStatus.Closed && t.ClosedAt is not null)
            .Select(t => (t.ClosedAt!.Value - t.CreatedAt - t.TimeOnHold).TotalSeconds)
            .ToList();

        return seconds.Count == 0 ? null : TimeSpan.FromSeconds(seconds.Average());
    }

    private static Dictionary<TKey, int> CountBy<TKey>(IEnumerable<Ticket> tickets, Func<Ticket, TKey> key)
        where TKey : notnull =>
        tickets.GroupBy(key).ToDictionary(g => g.Key, g => g.Count());
}
