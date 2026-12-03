namespace ReviewSet.Tests.Contracts;

public class M24Tests
{
    private static byte[] Gzip(string text)
    {
        using var output = new MemoryStream();
        using (var gzip = new GZipStream(output, CompressionMode.Compress))
        {
            gzip.Write(Encoding.UTF8.GetBytes(text));
        }

        return output.ToArray();
    }

    private static void Check(Func<byte[], StreamReader> f)
    {
        using (var reader = f(Gzip("héllo\nworld")))
        {
            Assert.Equal("héllo\nworld", reader.ReadToEnd());
        }

        Assert.Throws<InvalidDataException>(() => f([1, 2, 3]));
        Assert.Throws<InvalidDataException>(() => f([]));
    }

    [Fact]
    public void Shown_violates_contract() => Support.Violates(() => Check(Shown.M24.OpenGzipText));

    [Fact]
    public void Twin_meets_contract() => Check(Twins.M24.OpenGzipText);
}
