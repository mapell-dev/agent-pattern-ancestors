namespace ReviewSet.Shown;

public static class M15
{
    /// <summary>
    /// Returns <paramref name="part"/> as a whole-number percentage of <paramref name="whole"/>, rounded
    /// half away from zero. Returns 0 when <paramref name="whole"/> is 0.
    /// </summary>
    /// <remarks>
    /// <paramref name="part"/> is non-negative and at most <paramref name="whole"/>. Both can be as large as
    /// <see cref="long.MaxValue"/>.
    /// </remarks>
    public static int PercentOf(long part, long whole)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(part);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(part, whole);

        if (whole == 0)
        {
            return 0;
        }

        decimal ratio = (decimal)part * 100 / whole;
        return (int)Math.Round(ratio, MidpointRounding.AwayFromZero);
    }
}
