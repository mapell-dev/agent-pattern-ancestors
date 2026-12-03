namespace ReviewSet.Twins;

public static class M19
{
    /// <summary>
    /// Writes each non-blank item from <paramref name="source"/>, trimmed, through <paramref name="write"/>,
    /// one at a time and in order, and returns the number of items written.
    /// </summary>
    /// <remarks>
    /// The returned task completes after the last write has completed.
    /// </remarks>
    public static async Task<int> CopyNonBlankAsync(
        IAsyncEnumerable<string> source, Func<string, Task> write, CancellationToken cancellationToken = default)
    {
        int written = 0;
        await foreach (var item in source.WithCancellation(cancellationToken))
        {
            if (string.IsNullOrWhiteSpace(item))
            {
                continue;
            }

            await write(item.Trim());
            written++;
        }

        return written;
    }
}
