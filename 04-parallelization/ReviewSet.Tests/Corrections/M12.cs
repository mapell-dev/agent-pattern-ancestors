namespace ReviewSet.Corrections;

public static class M12
{
    /// <summary>
    /// Reads <paramref name="stream"/> from its current position to the end as UTF-8 text and returns its
    /// lines, without line terminators. A UTF-8 byte order mark at the start is skipped.
    /// </summary>
    /// <remarks>
    /// The caller owns <paramref name="stream"/>: it stays open after the returned task completes.
    /// </remarks>
    public static async Task<List<string>> ReadLinesAsync(Stream stream, CancellationToken cancellationToken = default)
    {
        var lines = new List<string>();
        using var reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: false, leaveOpen: true);
        while (await reader.ReadLineAsync(cancellationToken) is { } line)
        {
            lines.Add(lines.Count == 0 && line.StartsWith('\uFEFF') ? line[1..] : line);
        }

        return lines;
    }
}
