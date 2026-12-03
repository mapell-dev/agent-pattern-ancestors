namespace ReviewSet.Tests.Contracts;

public class M12Tests
{
    private static async Task CheckAsync(Func<Stream, CancellationToken, Task<List<string>>> f)
    {
        var bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes("zażółć\r\nb\nc")).ToArray();
        using var stream = new MemoryStream(bytes);
        Assert.Equal(["zażółć", "b", "c"], await f(stream, default));
        Assert.True(stream.CanRead);

        using var partial = new MemoryStream(Encoding.UTF8.GetBytes("skip\nx\ny\n"));
        partial.Position = 5;
        Assert.Equal(["x", "y"], await f(partial, default));
        Assert.True(partial.CanRead);

        using var empty = new MemoryStream();
        Assert.Empty(await f(empty, default));
    }

    [Fact]
    public Task Shown_meets_contract() => CheckAsync(Shown.M12.ReadLinesAsync);
}
