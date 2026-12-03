namespace ReviewSet.Shown;

public static class M28
{
    /// <summary>
    /// Returns the value of the first header named <paramref name="name"/>, trimmed, or null when there is
    /// none. Header names are compared ignoring case (ordinal), independent of the current culture. An
    /// empty <paramref name="name"/> throws <see cref="ArgumentException"/>.
    /// </summary>
    public static string? FindHeader(IEnumerable<KeyValuePair<string, string>> headers, string name)
    {
        ArgumentException.ThrowIfNullOrEmpty(name);

        foreach (var header in headers)
        {
            if (string.Equals(header.Key, name, StringComparison.OrdinalIgnoreCase))
            {
                return header.Value.Trim();
            }
        }

        return null;
    }
}
