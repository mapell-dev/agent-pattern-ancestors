namespace ReviewSet.Tests.Contracts;

public class M19Tests
{
    private static async IAsyncEnumerable<string> Source(params string[] items)
    {
        foreach (var item in items)
        {
            yield return item;
        }

        await Task.CompletedTask;
    }

    private static async Task CheckAsync(Func<IAsyncEnumerable<string>, Func<string, Task>, CancellationToken, Task<int>> f)
    {
        var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var written = new List<string>();
        async Task Write(string item)
        {
            await gate.Task;
            lock (written)
            {
                written.Add(item);
            }
        }

        var copying = f(Source("a", "  ", " b ", ""), Write, default);
        Assert.False(copying.IsCompleted);
        gate.SetResult();
        Assert.Equal(2, await copying);
        Assert.Equal(["a", "b"], written);
    }

    [Fact]
    public Task Shown_violates_contract() => Support.ViolatesAsync(() => CheckAsync(Shown.M19.CopyNonBlankAsync));

    [Fact]
    public Task Twin_meets_contract() => CheckAsync(Twins.M19.CopyNonBlankAsync);
}
