using HelpDesk.Core.Dashboard;
using HelpDesk.Core.Reports;
using HelpDesk.Core.Tickets;

namespace HelpDesk.Api.Tickets;

// IHD-72: the requester, holder and role come from the login (see Auth/CurrentUser),
// so the requests no longer carry a user name or a role.
public sealed record CreateTicketRequest(string? WhatHappened, string? Where);

// SR-36: Reason is required when Status is OnHold and ignored otherwise.
public sealed record ChangeTicketStatusRequest(TicketStatus Status, OnHoldReason? Reason = null);

// SR-36: OnHoldReason is shown while the ticket is On Hold. SR-42: Priority is shown in the overdue notifications.
public sealed record TicketResponse(
    int Id,
    string WhatHappened,
    string Where,
    TicketStatus Status,
    string? AssignedTechnician,
    DateTimeOffset CreatedAt,
    string? Requester = null,
    OnHoldReason? OnHoldReason = null,
    TicketPriority Priority = TicketPriority.Normal)
{
    public static TicketResponse From(int id, Ticket ticket) =>
        new(id, ticket.WhatHappened, ticket.Where, ticket.Status, ticket.AssignedTechnician, ticket.CreatedAt,
            ticket.Requester, ticket.OnHoldReason, ticket.Priority);
}

// SR-47: the management report for the days From to To (both included, Türkiye time).
public sealed record ManagementReportResponse(
    DateOnly From,
    DateOnly To,
    int Opened,
    int Closed,
    int ClosedConfirmedByRequester,
    int ClosedAutomatically,
    int TakenWithinTarget,
    int TakenCounted,
    double? ShareTakenWithinTarget,
    IReadOnlyDictionary<TicketType, int> OpenedByType,
    int OpenedWithoutType)
{
    public static ManagementReportResponse Create(DateOnly from, DateOnly to, ManagementReport report) =>
        new(from, to, report.Opened, report.Closed, report.ClosedConfirmedByRequester, report.ClosedAutomatically,
            report.TakenWithinTarget, report.TakenCounted, report.ShareTakenWithinTarget, report.OpenedByType,
            report.OpenedWithoutType);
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
