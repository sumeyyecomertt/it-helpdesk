namespace HelpDesk.Core.Tickets;

// SR-12: ticket types set by IT staff (docs/requirements/requirements.md v1.1).
public enum TicketType
{
    Password,
    Printer,
    Network,
    Hardware,
    Software,
    NewEmployeeRequest,
    Other
}
