namespace ReviewSet.Twins;

public static class M03
{
    /// <summary>
    /// Returns the order total in cents: the sum of quantity times unit price over all lines, minus
    /// <paramref name="discountCents"/>, and never below zero.
    /// </summary>
    /// <remarks>
    /// Quantities and unit prices are non-negative, and a negative discount throws. A line total and the
    /// order total can each exceed <see cref="int.MaxValue"/> cents; the order total fits in a long.
    /// </remarks>
    public static long OrderTotalCents(IReadOnlyList<(int Quantity, int UnitCents)> lines, long discountCents)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(discountCents);

        long total = 0;
        foreach (var (quantity, unitCents) in lines)
        {
            total += (long)quantity * unitCents;
        }

        total -= discountCents;
        return total < 0 ? 0 : total;
    }
}
