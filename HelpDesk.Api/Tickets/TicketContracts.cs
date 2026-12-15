using HelpDesk.Core.Tickets;
using HelpDesk.Core.Users;

namespace HelpDesk.Api.Tickets;

// IHD-58: Requester is the user who reports the problem (SR-09, SR-10); until login exists
// (Sprint 3, IHD-72) it is sent with the request.
public sealed record CreateTicketRequest(string? WhatHappened, string? Where, string? Requester = null);

public sealed record ChangeTicketStatusRequest(TicketStatus Status, string? Technician = null);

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

public sealed record TakeTicketRequest(string? StaffMember, UserRole Role);