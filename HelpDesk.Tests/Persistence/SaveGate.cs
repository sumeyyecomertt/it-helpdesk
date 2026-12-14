using Microsoft.EntityFrameworkCore.Diagnostics;

namespace HelpDesk.Tests.Persistence;

// IHD-52: test helper that makes two requests really overlap.
// While it is held, every save waits until the given number of saves have arrived,
// so all requests have read the ticket before any of them writes it.
public sealed class SaveGate : SaveChangesInterceptor
{
    private static readonly TimeSpan MaxWait = TimeSpan.FromSeconds(10);

    private volatile Barrier? _barrier;

    public void HoldUntil(int saves) => _barrier = new Barrier(saves);

    public void Open() => _barrier = null;

    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData, InterceptionResult<int> result)
    {
        _barrier?.SignalAndWait(MaxWait);
        return result;
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        _barrier?.SignalAndWait(MaxWait, cancellationToken);
        return ValueTask.FromResult(result);
    }
}