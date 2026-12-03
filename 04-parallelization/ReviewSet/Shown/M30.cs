namespace ReviewSet.Shown;

public static class M30
{
    /// <summary>
    /// Returns the average order value, rounded to cents (half away from zero). An empty collection has
    /// an average of 0.
    /// </summary>
    public static decimal AverageOrderValue(IReadOnlyCollection<decimal> orderValues)
    {
        decimal total = 0m;
        foreach (var value in orderValues)
        {
            total += value;
        }

        decimal average = total / orderValues.Count;
        return Math.Round(average, 2, MidpointRounding.AwayFromZero);
    }
}
