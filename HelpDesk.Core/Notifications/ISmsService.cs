namespace HelpDesk.Core.Notifications;

// IHD-71 / SR-22: sends an SMS notification to a user.
// Only the simulated service (SimulatedSmsService) exists; no real SMS is sent.
public interface ISmsService
{
    void Send(string recipient, string text);
}
