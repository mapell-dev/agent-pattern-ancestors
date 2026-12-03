namespace ReviewSet.Shown;

public static class M31
{
    /// <summary>
    /// Returns <paramref name="ids"/> without duplicates, keeping the first occurrence of each id, in the
    /// original order. <paramref name="ids"/> is left unchanged.
    /// </summary>
    public static int[] RemoveDuplicates(int[] ids)
    {
        var seen = new HashSet<int>(ids.Length);
        var result = new List<int>(ids.Length);
        foreach (int id in ids)
        {
            if (seen.Add(id))
            {
                result.Add(id);
            }
        }

        return result.ToArray();
    }
}
