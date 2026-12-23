namespace HelpDesk.Core.Notifications;

// IHD-71 / SR-22: the simulated SMS service. It does not send anything;
// it only stores the messages so that tests and the demo can read them.
public sealed class SimulatedSmsService : ISmsService
{
    private readonly List<SmsMessage> _messages = new();
    private readonly object _lock = new();

    public IReadOnlyList<SmsMessage> Messages
    {
        get
        {
            lock (_lock)
            {
                return _messages.ToList();
            }
        }
    }

    public void Send(string recipient, string text)
    {
        lock (_lock)
        {
            _messages.Add(new SmsMessage(recipient, text));
        }
    }
}
