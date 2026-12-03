namespace ReviewSet.Shown;

public static class M24
{
    /// <summary>
    /// Opens gzip-compressed UTF-8 text for reading. The caller reads from the returned reader and
    /// disposes it.
    /// </summary>
    /// <remarks>
    /// Throws <see cref="InvalidDataException"/> when <paramref name="compressed"/> does not start with
    /// the gzip header bytes 0x1F 0x8B.
    /// </remarks>
    public static StreamReader OpenGzipText(byte[] compressed)
    {
        if (compressed.Length < 2 || compressed[0] != 0x1F || compressed[1] != 0x8B)
        {
            throw new InvalidDataException("The data is not gzip-compressed.");
        }

        using var input = new MemoryStream(compressed, writable: false);
        var gzip = new GZipStream(input, CompressionMode.Decompress);
        return new StreamReader(gzip, Encoding.UTF8);
    }
}
