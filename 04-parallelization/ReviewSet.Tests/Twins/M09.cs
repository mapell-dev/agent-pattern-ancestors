namespace ReviewSet.Twins;

public static class M09
{
    /// <summary>
    /// Parses a comma-separated list of labels. Labels are trimmed and empty entries are skipped. Labels
    /// that differ only in case are kept once, spelled as at their first occurrence.
    /// </summary>
    /// <remarks>
    /// A null or empty <paramref name="csv"/> gives an empty list. Case is compared ordinally.
    /// </remarks>
    public static List<string> ParseLabels(string? csv)
    {
        var labels = new List<string>();
        if (string.IsNullOrEmpty(csv))
        {
            return labels;
        }

        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var part in csv.Split(','))
        {
            var label = part.Trim();
            if (label.Length > 0 && seen.Add(label))
            {
                labels.Add(label);
            }
        }

        return labels;
    }
}
