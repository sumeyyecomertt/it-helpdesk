namespace HelpDesk.Core.Tickets;

// SR-36: why a ticket is On Hold. A reason is required when the ticket moves to On Hold,
// and it is shown to the requester.
public enum OnHoldReason
{
    WaitingForPart,
    WaitingForUser,
    WaitingForExternalCompany
}
