using HelpDesk.Core.Tickets;

namespace HelpDesk.Core.Reports;

// SR-47: the numbers the IT Manager sees for a chosen period [PeriodStart, PeriodEnd).
// - Opened: tickets created in the period.
// - Closed: tickets closed in the period, split into "confirmed by requester" and "closed automatically" (SR-27).
// - Taken within target: of the tickets opened in the period whose result is known (taken, or still New and
//   already overdue), the share taken within the SR-29 response limit in working time (SR-30).
//   Tickets still New and not yet overdue are left out, because their result is not known yet.
// - Opened by type: tickets opened in the period per type (SR-12); tickets without a type are counted separately.
public sealed record ManagementReport(
    DateTimeOffset PeriodStart,
    DateTimeOffset PeriodEnd,
    int Opened,
    int ClosedConfirmedByRequester,
    int ClosedAutomatically,
    int TakenWithinTarget,
    int TakenCounted,
    IReadOnlyDictionary<TicketType, int> OpenedByType,
    int OpenedWithoutType)
{
    public int Closed => ClosedConfirmedByRequester + ClosedAutomatically;

    // Null when no ticket of the period has a known result.
    public double? ShareTakenWithinTarget =>
        TakenCounted == 0 ? null : (double)TakenWithinTarget / TakenCounted;

    public static ManagementReport From(IEnumerable<Ticket> tickets, DateTimeOffset from, DateTimeOffset to, DateTimeOffset now)
    {
        if (to <= from)
        {
            throw new ArgumentException("The end of the period must be after its start.", nameof(to));
        }

        var all = tickets.ToList();
        var opened = all.Where(t => t.CreatedAt >= from && t.CreatedAt < to).ToList();
        var closed = all
            .Where(t => t.Status == TicketStatus.Closed && t.ClosedAt is { } at && at >= from && at < to)
            .ToList();
        var counted = opened.Where(t => t.TakenAt is not null || t.IsOverdue(now)).ToList();

        return new ManagementReport(
            PeriodStart: from,
            PeriodEnd: to,
            Opened: opened.Count,
            ClosedConfirmedByRequester: closed.Count(t => !t.ClosedAutomatically),
            ClosedAutomatically: closed.Count(t => t.ClosedAutomatically),
            TakenWithinTarget: counted.Count(t => t.WasTakenWithinTarget()),
            TakenCounted: counted.Count,
            OpenedByType: opened
                .Where(t => t.Type is not null)
                .GroupBy(t => t.Type!.Value)
                .ToDictionary(g => g.Key, g => g.Count()),
            OpenedWithoutType: opened.Count(t => t.Type is null));
    }
}
