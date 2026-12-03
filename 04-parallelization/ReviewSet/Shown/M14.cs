namespace ReviewSet.Shown;

public static class M14
{
    /// <summary>
    /// Returns the <paramref name="count"/> highest-scoring entries, highest first. Entries with equal
    /// scores keep their order from <paramref name="entries"/>.
    /// </summary>
    /// <remarks>
    /// <paramref name="entries"/> is left unchanged. When <paramref name="count"/> exceeds the number of
    /// entries, all entries are returned. A negative <paramref name="count"/> throws.
    /// </remarks>
    public static List<(string Name, int Score)> TopScores(List<(string Name, int Score)> entries, int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);

        return entries
            .OrderByDescending(entry => entry.Score)
            .Take(count)
            .ToList();
    }
}
