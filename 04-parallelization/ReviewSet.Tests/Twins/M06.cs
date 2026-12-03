namespace ReviewSet.Twins;

public static class M06
{
    /// <summary>
    /// Returns the median of <paramref name="values"/>: the middle value of the sorted values, or the
    /// mean of the two middle values when the count is even.
    /// </summary>
    /// <remarks>
    /// <paramref name="values"/> must not be empty. It is left unchanged.
    /// </remarks>
    public static double Median(int[] values)
    {
        if (values.Length == 0)
        {
            throw new ArgumentException("At least one value is required.", nameof(values));
        }

        values = [.. values.Order()];
        int middle = values.Length / 2;
        return values.Length % 2 == 1
            ? values[middle]
            : (values[middle - 1] + (double)values[middle]) / 2;
    }
}
