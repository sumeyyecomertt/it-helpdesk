namespace HelpDesk.Core.Calendar;

public static class BusinessCalendar
{
    private static readonly TimeSpan TurkeyOffset = TimeSpan.FromHours(3);

    private static readonly HashSet<DateOnly> PublicHolidays = new()
    {
        new(2026, 1, 1), new(2026, 3, 20), new(2026, 3, 21), new(2026, 3, 22), new(2026, 4, 23),
        new(2026, 5, 1), new(2026, 5, 19), new(2026, 5, 27), new(2026, 5, 28), new(2026, 5, 29),
        new(2026, 5, 30), new(2026, 7, 15), new(2026, 8, 30), new(2026, 10, 29),
        new(2027, 1, 1), new(2027, 3, 9), new(2027, 3, 10), new(2027, 3, 11), new(2027, 4, 23),
        new(2027, 5, 1), new(2027, 5, 16), new(2027, 5, 17), new(2027, 5, 18), new(2027, 5, 19),
        new(2027, 7, 15), new(2027, 8, 30), new(2027, 10, 29),
    };

    public static TimeSpan WorkingTimeBetween(DateTimeOffset start, DateTimeOffset end)
    {
        if (end <= start)
        {
            return TimeSpan.Zero;
        }

        var from = start.ToOffset(TurkeyOffset);
        var to = end.ToOffset(TurkeyOffset);
        var total = TimeSpan.Zero;

        for (var day = DateOnly.FromDateTime(from.DateTime); day <= DateOnly.FromDateTime(to.DateTime); day = day.AddDays(1))
        {
            if (day.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday || PublicHolidays.Contains(day))
            {
                continue;
            }

            var open = new DateTimeOffset(day.ToDateTime(new TimeOnly(8, 30)), TurkeyOffset);
            var close = new DateTimeOffset(day.ToDateTime(new TimeOnly(17, 30)), TurkeyOffset);
            var periodStart = from > open ? from : open;
            var periodEnd = to < close ? to : close;

            if (periodEnd > periodStart)
            {
                total += periodEnd - periodStart;
            }
        }

        return total;
    }
}