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
