using HelpDesk.Core.Tickets;
using HelpDesk.Core.Users;

namespace HelpDesk.Api.Tickets;

// IHD-58: Requester is the user who reports the problem (SR-09, SR-10); until login exists
// (Sprint 3, IHD-72) it is sent with the request.
public sealed record CreateTicketRequest(string? WhatHappened, string? Where, string? Requester = null);

// IHD-91 / IHD-92: Role is sent with status changes until login exists (Sprint 3, IHD-72).
public sealed record ChangeTicketStatusRequest(TicketStatus Status, string? Technician = null, UserRole? Role = null);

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

// IHD-58 / SR-23: the requester's answer to a Resolved ticket.
public sealed record AnswerTicketRequest(RequesterAnswer Answer, string? User, UserRole Role);

// IHD-58 / SR-16: the IT Manager assigns or reassigns a ticket.
public sealed record ReassignTicketRequest(string? NewHolder, UserRole Role);
