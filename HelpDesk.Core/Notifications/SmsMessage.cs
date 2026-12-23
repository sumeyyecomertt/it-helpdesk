namespace HelpDesk.Core.Notifications;

// IHD-71 / SR-22: one SMS stored by the simulated SMS service.
public sealed record SmsMessage(string Recipient, string Text);
