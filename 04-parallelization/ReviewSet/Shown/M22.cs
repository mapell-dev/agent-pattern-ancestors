namespace ReviewSet.Shown;

public static class M22
{
    /// <summary>
    /// Splits CSV text into rows of fields. Rows are separated by "\n", "\r\n" or a lone "\r", and fields
    /// by ','. Fields are trimmed and blank rows are skipped. Quoting is not supported.
    /// </summary>
    /// <remarks>
    /// Rows are read lazily: the caller may enumerate the result after this method returns, and may
    /// enumerate it more than once.
    /// </remarks>
    public static IEnumerable<string[]> ReadRows(string csv)
    {
        using var reader = new StringReader(csv);
        while (reader.ReadLine() is { } line)
        {
            if (!string.IsNullOrWhiteSpace(line))
            {
                yield return line.Split(',').Select(field => field.Trim()).ToArray();
            }
        }
    }
}
