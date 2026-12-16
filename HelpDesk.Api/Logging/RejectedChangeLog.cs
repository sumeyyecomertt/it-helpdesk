using HelpDesk.Core.Tickets;

namespace HelpDesk.Api.Logging;

// IHD-59: logs a rejected change so errors can be found in the logs.
// Only the action, the ticket number and the current status are written:
// no names, no ticket text and no passwords (the rule messages can contain a person's name).
public static class RejectedChangeLog
{
    public static void LogRejectedChange(this ILogger logger, string action, int ticketId, TicketStatus currentStatus) =>
        logger.LogWarning(
            "Rejected {Action} for ticket {TicketId}; current status {CurrentStatus}.",
            action,
            ticketId,
            currentStatus);
}
