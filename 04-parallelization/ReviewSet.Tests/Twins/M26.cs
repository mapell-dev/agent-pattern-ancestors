namespace ReviewSet.Twins;

public static class M26
{
    /// <summary>
    /// Builds a manifest with one "key=value" line per entry, each ending in "\n", sorted by key in
    /// ordinal order so that the manifest is the same on every machine whatever its culture settings.
    /// </summary>
    /// <remarks>
    /// Keys contain no '=' or line breaks. A value that contains '\n' throws <see cref="ArgumentException"/>.
    /// </remarks>
    public static string BuildManifest(IReadOnlyDictionary<string, string> entries)
    {
        var builder = new StringBuilder();
        foreach (var key in entries.Keys.Order(StringComparer.Ordinal))
        {
            var value = entries[key];
            if (value.Contains('\n'))
            {
                throw new ArgumentException($"The value for '{key}' contains a line break.", nameof(entries));
            }

            builder.Append(key).Append('=').Append(value).Append('\n');
        }

        return builder.ToString();
    }
}
