namespace HelpDesk.Core.Tickets;

using HelpDesk.Core.Users;

// IHD-56 / SR-31: one entry in a ticket's status history.
public sealed record StatusChange(
    TicketStatus OldStatus,
    TicketStatus NewStatus,
    UserRole Role,
    DateTimeOffset ChangedAt);