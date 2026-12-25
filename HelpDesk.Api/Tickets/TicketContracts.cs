using HelpDesk.Core.Dashboard;
using HelpDesk.Core.Tickets;

namespace HelpDesk.Api.Tickets;

// IHD-72: the requester, holder and role come from the login (see Auth/CurrentUser),
// so the requests no longer carry a user name or a role.
public sealed record CreateTicketRequest(string? WhatHappened, string? Where);

public sealed record ChangeTicketStatusRequest(TicketStatus Status);

public sealed record TicketResponse(
    int Id,
    string WhatHappened,
    string Where,
    TicketStatus Status,
    string? AssignedTechnician,
    DateTimeOffset CreatedAt,
    string? Requester = null)
{
    public static TicketResponse From(int id, Ticket ticket) =>
        new(id, ticket.WhatHappened, ticket.Where, ticket.Status, ticket.AssignedTechnician, ticket.CreatedAt,
            ticket.Requester);
}

// IHD-58 / SR-23: the requester's answer to a Resolved ticket.
public sealed record AnswerTicketRequest(RequesterAnswer Answer);

// IHD-58 / SR-16: the IT Manager assigns or reassigns a ticket to an IT staff member (by email).
public sealed record ReassignTicketRequest(string? NewHolder);

// IHD-73 / SR-33: the dashboard sections, in the order of the requirement, then the average (SR-35).
public sealed record DashboardResponse(
    int OverdueCount,
    IReadOnlyList<TicketResponse> OverdueTickets,
    int Untaken,
    int UntakenUrgent,
    IReadOnlyDictionary<string, int> OpenPerStaff,
    IReadOnlyDictionary<TicketStatus, int> OpenByStatus,
    IReadOnlyDictionary<TicketPriority, int> OpenByPriority,
    IReadOnlyDictionary<TicketType, int> OpenByType,
    int FlaggedCount,
    IReadOnlyList<TicketResponse> FlaggedTickets,
    double? AverageResolutionHours)
{
    public static DashboardResponse From(
        DashboardSummary summary,
        IReadOnlyList<TicketResponse> overdue,
        IReadOnlyList<TicketResponse> flagged) =>
        new(summary.Overdue, overdue, summary.Untaken, summary.UntakenUrgent, summary.OpenPerStaff,
            summary.OpenByStatus, summary.OpenByPriority, summary.OpenByType, summary.FlaggedForItManager,
            flagged, summary.AverageResolutionTime?.TotalHours);
}
