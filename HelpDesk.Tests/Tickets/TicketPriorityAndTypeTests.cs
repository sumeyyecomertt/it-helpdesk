using HelpDesk.Core.Tickets;
using HelpDesk.Core.Users;
using HelpDesk.Tests.TestDoubles;

namespace HelpDesk.Tests.Tickets;

// IHD-57 / SR-07, SR-11, SR-12: priority defaults to Normal, only Urgent or Normal
// are allowed, only IT staff can change priority (with a reason when lowering from
// Urgent to Normal), and only IT staff can set a valid ticket type.
public class TicketPriorityAndTypeTests
{
    private static readonly DateTimeOffset FixedNow =
        new(2026, 12, 16, 10, 0, 0, TimeSpan.Zero);

    [Fact]
    public void NewTicket_WithoutPriority_DefaultsToNormal()
    {
        var ticket = CreateTicket();

        Assert.Equal(TicketPriority.Normal, ticket.Priority);
    }

    [Fact]
    public void NewTicket_WithUrgentPriority_StoresUrgent()
    {
        var ticket = CreateTicket(priority: TicketPriority.Urgent);

        Assert.Equal(TicketPriority.Urgent, ticket.Priority);
    }

    [Fact]
    public void NewTicket_WithInvalidPriority_IsRejected()
    {
        var error = Record.Exception(() => CreateTicket(priority: (TicketPriority)99));

        Assert.IsType<ArgumentOutOfRangeException>(error);
    }

    [Fact]
    public void ChangePriority_ByTechnician_ChangesPriority()
    {
        var ticket = CreateTicket();

        ticket.ChangePriority(TicketPriority.Urgent, UserRole.Technician);

        Assert.Equal(TicketPriority.Urgent, ticket.Priority);
    }

    [Fact]
    public void ChangePriority_ByItManager_ChangesPriority()
    {
        var ticket = CreateTicket();

        ticket.ChangePriority(TicketPriority.Urgent, UserRole.ITManager);

        Assert.Equal(TicketPriority.Urgent, ticket.Priority);
    }

    [Fact]
    public void ChangePriority_LoweredFromUrgentToNormalWithReason_UpdatesPriorityAndStoresReason()
    {
        var ticket = CreateTicket(priority: TicketPriority.Urgent);

        ticket.ChangePriority(TicketPriority.Normal, UserRole.Technician, "Only one workstation affected.");

        Assert.Equal(TicketPriority.Normal, ticket.Priority);
        Assert.Equal("Only one workstation affected.", ticket.PriorityLoweringReason);
    }

    [Fact]
    public void ChangePriority_LoweredFromUrgentToNormalWithoutReason_IsRejectedAndKeepsPriority()
    {
        var ticket = CreateTicket(priority: TicketPriority.Urgent);

        var error = Record.Exception(() => ticket.ChangePriority(TicketPriority.Normal, UserRole.Technician));

        Assert.IsType<ArgumentException>(error);
        Assert.Equal(TicketPriority.Urgent, ticket.Priority);
    }

    [Fact]
    public void ChangePriority_ByRequester_IsRejectedAndKeepsPriority()
    {
        var ticket = CreateTicket();

        var error = Record.Exception(() => ticket.ChangePriority(TicketPriority.Urgent, UserRole.Requester));

        Assert.IsType<InvalidOperationException>(error);
        Assert.Equal(TicketPriority.Normal, ticket.Priority);
    }

    [Fact]
    public void ChangePriority_WithInvalidPriority_IsRejectedAndKeepsPriority()
    {
        var ticket = CreateTicket();

        var error = Record.Exception(() => ticket.ChangePriority((TicketPriority)99, UserRole.Technician));

        Assert.IsType<ArgumentOutOfRangeException>(error);
        Assert.Equal(TicketPriority.Normal, ticket.Priority);
    }

    [Theory]
    [InlineData(TicketType.Password)]
    [InlineData(TicketType.Printer)]
    [InlineData(TicketType.Network)]
    [InlineData(TicketType.Hardware)]
    [InlineData(TicketType.Software)]
    [InlineData(TicketType.NewEmployeeRequest)]
    [InlineData(TicketType.Other)]
    public void SetType_ByTechnician_StoresAllowedType(TicketType type)
    {
        var ticket = CreateTicket();

        ticket.SetType(type, UserRole.Technician);

        Assert.Equal(type, ticket.Type);
    }

    [Fact]
    public void SetType_ByItManager_StoresType()
    {
        var ticket = CreateTicket();

        ticket.SetType(TicketType.Network, UserRole.ITManager);

        Assert.Equal(TicketType.Network, ticket.Type);
    }

    [Fact]
    public void SetType_ByRequester_IsRejectedAndLeavesTypeUnchanged()
    {
        var ticket = CreateTicket();

        var error = Record.Exception(() => ticket.SetType(TicketType.Printer, UserRole.Requester));

        Assert.IsType<InvalidOperationException>(error);
        Assert.Null(ticket.Type);
    }

    [Fact]
    public void SetType_WithInvalidType_IsRejectedAndLeavesTypeUnchanged()
    {
        var ticket = CreateTicket();

        var error = Record.Exception(() => ticket.SetType((TicketType)99, UserRole.Technician));

        Assert.IsType<ArgumentOutOfRangeException>(error);
        Assert.Null(ticket.Type);
    }

    [Fact]
    public void ClosedTicket_CannotChangePriorityOrType()
    {
        var ticket = new Ticket(new FixedClock(FixedNow), "Printer jammed", "Floor 2", TicketStatus.Closed);

        var priorityError = Record.Exception(() => ticket.ChangePriority(TicketPriority.Urgent, UserRole.Technician));
        var typeError = Record.Exception(() => ticket.SetType(TicketType.Printer, UserRole.Technician));

        Assert.IsType<InvalidOperationException>(priorityError);
        Assert.IsType<InvalidOperationException>(typeError);
        Assert.Equal(TicketPriority.Normal, ticket.Priority);
        Assert.Null(ticket.Type);
    }

    private static Ticket CreateTicket(TicketPriority? priority = null) =>
        new(new FixedClock(FixedNow), "Scanner offline", "Warehouse 1, Line 2", "Ayse", priority);
}
