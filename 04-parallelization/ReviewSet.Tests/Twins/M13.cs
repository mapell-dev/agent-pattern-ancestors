namespace ReviewSet.Twins;

public static class M13
{
    /// <summary>
    /// Converts a duration such as "90s", "15m", "2h" or "1d" to seconds. The number is an integer from 0
    /// to 2147483647 written with ASCII digits, and the unit is one of s (seconds), m (minutes), h (hours)
    /// or d (days).
    /// </summary>
    /// <remarks>
    /// Any other input throws <see cref="FormatException"/>.
    /// </remarks>
    public static long ToSeconds(string duration)
    {
        if (duration.Length < 2
            || !int.TryParse(duration.AsSpan(0, duration.Length - 1), NumberStyles.None, CultureInfo.InvariantCulture, out int amount))
        {
            throw new FormatException($"Invalid duration: '{duration}'.");
        }

        long unitSeconds = duration[^1] switch
        {
            's' => 1,
            'm' => 60,
            'h' => 3600,
            'd' => 86400,
            _ => throw new FormatException($"Unknown unit in '{duration}'."),
        };

        return amount * unitSeconds;
    }
}
