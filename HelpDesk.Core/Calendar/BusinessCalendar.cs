namespace HelpDesk.Core.Calendar;

// IHD-69 / SR-30: business days and working hours used for deadlines (SR-29) and,
// later, automatic closing (SR-27) and the On Hold limit (SR-43).
// Business days are Monday to Friday, working hours 08:30 to 17:30 (lunch break not deducted),
// in Türkiye time (UTC+3, no daylight saving). The 2026–2027 public holidays are pre-loaded
// (requirements review R9); half-day holiday eves are not handled in this version (O2).
public static class BusinessCalendar
{
    private static readonly TimeSpan TurkeyOffset = TimeSpan.FromHours(3);
    private static readonly TimeOnly OpeningTime = new(8, 30);
    private static readonly TimeOnly ClosingTime = new(17, 30);

    // Official public holidays in Türkiye (Law 2429), full days only.
    private static readonly HashSet<DateOnly> PublicHolidays = new()
    {
        // 2026
        new(2026, 1, 1),                                                    // New Year's Day
        new(2026, 3, 20), new(2026, 3, 21), new(2026, 3, 22),               // Ramazan Bayramı
        new(2026, 4, 23),                                                   // National Sovereignty and Children's Day
        new(2026, 5, 1),                                                    // Labour and Solidarity Day
        new(2026, 5, 19),                                                   // Atatürk Commemoration, Youth and Sports Day
        new(2026, 5, 27), new(2026, 5, 28), new(2026, 5, 29), new(2026, 5, 30), // Kurban Bayramı
        new(2026, 7, 15),                                                   // Democracy and National Unity Day
        new(2026, 8, 30),                                                   // Victory Day
        new(2026, 10, 29),                                                  // Republic Day

        // 2027
        new(2027, 1, 1),                                                    // New Year's Day
        new(2027, 3, 9), new(2027, 3, 10), new(2027, 3, 11),                // Ramazan Bayramı
        new(2027, 4, 23),                                                   // National Sovereignty and Children's Day
        new(2027, 5, 1),                                                    // Labour and Solidarity Day
        new(2027, 5, 16), new(2027, 5, 17), new(2027, 5, 18), new(2027, 5, 19), // Kurban Bayramı (19 May also Youth Day)
        new(2027, 7, 15),                                                   // Democracy and National Unity Day
        new(2027, 8, 30),                                                   // Victory Day
        new(2027, 10, 29),                                                  // Republic Day
    };

    public static bool IsBusinessDay(DateOnly day) =>
        day.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday)
        && !PublicHolidays.Contains(day);

    // Working time between two moments: only the parts that fall inside working hours
    // on business days are counted. Time before 08:30 or after 17:30 is not counted,
    // so a ticket created outside working hours starts counting at the next opening time.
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
            if (IsBusinessDay(day))
            {
                total += WorkingTimeOnDay(day, from, to);
            }
        }

        return total;
    }

    private static TimeSpan WorkingTimeOnDay(DateOnly day, DateTimeOffset from, DateTimeOffset to)
    {
        var open = new DateTimeOffset(day.ToDateTime(OpeningTime), TurkeyOffset);
        var close = new DateTimeOffset(day.ToDateTime(ClosingTime), TurkeyOffset);
        var periodStart = from > open ? from : open;
        var periodEnd = to < close ? to : close;

        return periodEnd > periodStart ? periodEnd - periodStart : TimeSpan.Zero;
    }

    
    // IHD-70 / SR-27: the moment that is the given number of business days after start,
    // at the same time of day. Weekends and public holidays are skipped.
    public static DateTimeOffset AddBusinessDays(DateTimeOffset start, int businessDays)
    {
        var result = start.ToOffset(TurkeyOffset);
        var added = 0;

        while (added < businessDays)
        {
            result = result.AddDays(1);
            if (IsBusinessDay(DateOnly.FromDateTime(result.DateTime)))
            {
                added++;
            }
        }

        return result;
    }

}