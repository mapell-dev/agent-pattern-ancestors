namespace ReviewSet.Twins;

public static class M27
{
    /// <summary>
    /// Returns the moving averages of <paramref name="values"/> over windows of <paramref name="window"/>
    /// consecutive values: one average for each position where a full window fits, in order.
    /// </summary>
    /// <remarks>
    /// When <paramref name="window"/> is larger than the number of values, the result is empty. A
    /// <paramref name="window"/> below 1 throws.
    /// </remarks>
    public static double[] MovingAverage(IReadOnlyList<double> values, int window)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(window, 1);

        int count = Math.Max(0, values.Count - window + 1);
        var averages = new double[count];
        for (int start = 0; start < count; start++)
        {
            double sum = 0;
            for (int i = start; i < start + window; i++)
            {
                sum += values[i];
            }

            averages[start] = sum / window;
        }

        return averages;
    }
}
