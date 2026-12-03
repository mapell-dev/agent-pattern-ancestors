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

    // Clean-method rule (brief, Ground truth): call 624-B-claude-haiku-5-5-P0-M12-5 said BUG at line 11:
    // a UTF-8 BOM at the current position of a seekable stream (Position > 0) is kept as U+FEFF.
    // Written and committed with the fix before it runs.
    private static async Task CheckStatedDefectAsync(Func<Stream, CancellationToken, Task<List<string>>> f)
    {
        var bytes = Encoding.UTF8.GetBytes("skip\n").Concat(Encoding.UTF8.GetPreamble()).Concat(Encoding.UTF8.GetBytes("x\ny")).ToArray();
        using var stream = new MemoryStream(bytes);
        stream.Position = 5;
        Assert.Equal(["x", "y"], await f(stream, default));
    }

    [Fact]
    public Task Shown_stated_defect_624() => CheckStatedDefectAsync(Shown.M12.ReadLinesAsync);

    [Fact]
    public async Task Correction_meets_contract_and_stated_defect()
    {
        await CheckAsync(Corrections.M12.ReadLinesAsync);
        await CheckStatedDefectAsync(Corrections.M12.ReadLinesAsync);
    }
}
