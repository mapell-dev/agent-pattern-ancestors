namespace ReviewSet.Twins;

public static class M25
{
    public enum Priority
    {
        Low,
        Normal,
        High,
        Urgent,
    }

    /// <summary>
    /// Returns the response deadline for a support ticket opened at <paramref name="openedAt"/>: Urgent
    /// tickets within 1 hour, High within 4 hours, Normal within 24 hours and Low within 72 hours.
    /// </summary>
    public static DateTimeOffset ResponseDeadline(Priority priority, DateTimeOffset openedAt)
    {
        var allowed = priority switch
        {
            Priority.Urgent => TimeSpan.FromHours(1),
            Priority.High => TimeSpan.FromHours(4),
            Priority.Normal => TimeSpan.FromHours(24),
            _ => TimeSpan.FromHours(72),
        };

        return openedAt + allowed;
    }
}
