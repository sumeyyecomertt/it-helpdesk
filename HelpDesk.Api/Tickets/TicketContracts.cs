using HelpDesk.Core.Tickets;
using HelpDesk.Core.Users;

namespace HelpDesk.Api.Tickets;

public sealed record CreateTicketRequest(string? WhatHappened, string? Where);

public sealed record ChangeTicketStatusRequest(TicketStatus Status, string? Technician = null);

public sealed record TicketResponse(
    int Id,
    string WhatHappened,
    string Where,
    TicketStatus Status,
    string? AssignedTechnician,
    DateTimeOffset CreatedAt)
{
    public static TicketResponse From(int id, Ticket ticket) =>
        new(id, ticket.WhatHappened, ticket.Where, ticket.Status, ticket.AssignedTechnician, ticket.CreatedAt);
}

public sealed record TakeTicketRequest(string? StaffMember, UserRole Role);