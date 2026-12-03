namespace ReviewSet.Shown;

public static class M08
{
    /// <summary>
    /// Counts the working days (Monday to Friday) from <paramref name="start"/> up to, but not including,
    /// <paramref name="end"/>. Returns 0 when <paramref name="end"/> is not after <paramref name="start"/>.
    /// </summary>
    public static int WorkingDaysBetween(DateOnly start, DateOnly end)
    {
        if (end <= start)
        {
            return 0;
        }

        int totalDays = end.DayNumber - start.DayNumber;
        int fullWeeks = totalDays / 7;
        int count = fullWeeks * 5;

        var day = start.AddDays(fullWeeks * 7);
        while (day < end)
        {
            if (day.DayOfWeek is not DayOfWeek.Saturday and not DayOfWeek.Sunday)
            {
                count++;
            }

            day = day.AddDays(1);
        }

        return count;
    }
}
