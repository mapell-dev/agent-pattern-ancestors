namespace ReviewSet.Shown;

public static class M01
{
    /// <summary>
    /// Returns the tags from <paramref name="candidates"/> that appear in <paramref name="allowed"/>.
    /// </summary>
    /// <remarks>
    /// Tags are ASCII identifiers. Candidates are trimmed, and matching ignores case and must not depend on
    /// the current culture. The result keeps the order of <paramref name="candidates"/> and holds each
    /// allowed tag at most once, spelled as in <paramref name="allowed"/>. Allowed tags are distinct
    /// ignoring case.
    /// </remarks>
    public static List<string> FilterAllowedTags(IEnumerable<string> candidates, IReadOnlyList<string> allowed)
    {
        var result = new List<string>();
        foreach (var candidate in candidates)
        {
            var tag = candidate.Trim();
            foreach (var known in allowed)
            {
                if (string.Equals(tag, known, StringComparison.CurrentCultureIgnoreCase) && !result.Contains(known))
                {
                    result.Add(known);
                    break;
                }
            }
        }

        return result;
    }
}
