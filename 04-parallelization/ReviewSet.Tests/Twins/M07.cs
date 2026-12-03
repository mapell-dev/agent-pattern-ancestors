namespace ReviewSet.Twins;

public static class M07
{
    /// <summary>
    /// Shortens <paramref name="text"/> for display. Text of at most <paramref name="maxLength"/>
    /// characters is returned unchanged. Longer text is cut and ends with "…", so that the result is
    /// exactly <paramref name="maxLength"/> characters long.
    /// </summary>
    /// <remarks>
    /// Lengths are counted as <see cref="string.Length"/>. <paramref name="maxLength"/> is at least 1.
    /// </remarks>
    public static string Truncate(string text, int maxLength)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(maxLength, 1);

        if (text.Length <= maxLength)
        {
            return text;
        }

        return string.Concat(text.AsSpan(0, maxLength - 1), "…");
    }
}
