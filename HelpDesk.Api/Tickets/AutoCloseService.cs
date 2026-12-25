namespace HelpDesk.Api.Tickets;

// IHD-70 fix / SR-27: runs automatic closing on a regular schedule while the API is running.
// The interval is set with "AutoClose:Interval" (default 15 minutes).
public sealed class AutoCloseService : BackgroundService
{
    private readonly IServiceScopeFactory _scopes;
    private readonly ILogger<AutoCloseService> _logger;
    private readonly TimeSpan _interval;

    public AutoCloseService(IServiceScopeFactory scopes, IConfiguration configuration, ILogger<AutoCloseService> logger)
    {
        _scopes = scopes;
        _logger = logger;
        _interval = configuration.GetValue<TimeSpan?>("AutoClose:Interval") ?? TimeSpan.FromMinutes(15);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(_interval);

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                using var scope = _scopes.CreateScope();
                var closed = scope.ServiceProvider.GetRequiredService<AutoCloseJob>().Run();

                if (closed > 0)
                {
                    _logger.LogInformation("Automatically closed {Count} resolved ticket(s).", closed);
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Automatic closing failed; it will be tried again at the next run.");
            }
        }
    }
}