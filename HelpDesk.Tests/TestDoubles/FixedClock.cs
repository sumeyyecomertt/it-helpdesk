namespace HelpDesk.Tests.TestDoubles;

/// <summary>
/// Test clock that always returns the same time (SR-32: one adjustable clock source).
/// Shared by all time-based tests.
/// </summary>
public sealed class FixedClock : TimeProvider
{
    private readonly DateTimeOffset _now;

    public FixedClock(DateTimeOffset now) => _now = now;

    public override DateTimeOffset GetUtcNow() => _now;
}
