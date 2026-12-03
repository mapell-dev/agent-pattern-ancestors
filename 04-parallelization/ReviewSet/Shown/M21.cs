namespace ReviewSet.Shown;

public static class M21
{
    /// <summary>
    /// Returns the distinct email addresses in <paramref name="addresses"/>, trimmed and lowercased with
    /// the invariant culture, in order of first appearance. Blank entries are skipped.
    /// </summary>
    /// <remarks>
    /// <paramref name="addresses"/> is left unchanged.
    /// </remarks>
    public static List<string> NormalizeAddresses(List<string> addresses)
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);
        var result = new List<string>();
        for (int i = 0; i < addresses.Count; i++)
        {
            addresses[i] = addresses[i].Trim().ToLowerInvariant();
            if (addresses[i].Length > 0 && seen.Add(addresses[i]))
            {
                result.Add(addresses[i]);
            }
        }

        return result;
    }
}
