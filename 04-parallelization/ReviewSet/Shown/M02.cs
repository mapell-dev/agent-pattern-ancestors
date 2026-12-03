namespace ReviewSet.Shown;

public static class M02
{
    /// <summary>
    /// Returns the non-blank lines of <paramref name="text"/>, trimmed, in order.
    /// </summary>
    /// <remarks>
    /// Lines are separated by "\n", "\r\n" or a lone "\r". The caller may enumerate the result after this
    /// method returns, and may enumerate it more than once.
    /// </remarks>
    public static IEnumerable<string> NonBlankLines(string text)
    {
        using var reader = new StringReader(text);
        return ReadAll(reader).Select(line => line.Trim()).Where(line => line.Length > 0);

        static IEnumerable<string> ReadAll(TextReader reader)
        {
            string? line;
            while ((line = reader.ReadLine()) is not null)
            {
                yield return line;
            }
        }
    }
}
