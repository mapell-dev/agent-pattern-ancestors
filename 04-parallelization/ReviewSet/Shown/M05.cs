namespace ReviewSet.Shown;

public static class M05
{
    /// <summary>
    /// Turns a title into a URL slug: lowercase ASCII letters and digits in runs separated by single
    /// hyphens, at most <paramref name="maxLength"/> characters, with no leading or trailing hyphen.
    /// </summary>
    /// <remarks>
    /// Every character that is not an ASCII letter or digit acts as a separator. A null or blank title
    /// gives an empty string. The result does not depend on the current culture.
    /// <paramref name="maxLength"/> is at least 1; a smaller value throws.
    /// </remarks>
    public static string Slugify(string? title, int maxLength = 60)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(maxLength, 1);
        if (string.IsNullOrWhiteSpace(title))
        {
            return string.Empty;
        }

        var slug = new StringBuilder(title.Length);
        foreach (char c in title)
        {
            if (char.IsAsciiLetterOrDigit(c))
            {
                slug.Append(char.ToLowerInvariant(c));
            }
            else if (slug.Length > 0 && slug[^1] != '-')
            {
                slug.Append('-');
            }
        }

        return slug.ToString(0, Math.Min(slug.Length, maxLength)).TrimEnd('-');
    }
}
