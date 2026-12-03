namespace ReviewSet.Tests.Contracts;

public class M10Tests
{
    private static async Task CheckAsync(Func<Func<Task<int>>, int, Func<int, Task>, Task<int>> f)
    {
        int calls = 0;
        var delays = new List<int>();
        Task<int> FailTwice() => ++calls <= 2 ? Task.FromException<int>(new IOException($"fail {calls}")) : Task.FromResult(7);
        Assert.Equal(7, await f(FailTwice, 3, n => { delays.Add(n); return Task.CompletedTask; }));
        Assert.Equal(3, calls);
        Assert.Equal([1, 2], delays);

        calls = 0;
        delays.Clear();
        var error = await Assert.ThrowsAsync<IOException>(() => f(FailTwice, 2, n => { delays.Add(n); return Task.CompletedTask; }));
        Assert.Equal("fail 2", error.Message);
        Assert.Equal([1], delays);

        var gate = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
        var pending = f(() => gate.Task, 1, _ => Task.CompletedTask);
        Assert.False(pending.IsCompleted);
        gate.SetResult(5);
        Assert.Equal(5, await pending);

        var delayGate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        calls = 0;
        var delayed = f(FailTwice, 3, _ => delayGate.Task);
        Assert.False(delayed.IsCompleted);
        Assert.Equal(1, calls);
        delayGate.SetResult();
        Assert.Equal(7, await delayed);

        await Assert.ThrowsAnyAsync<ArgumentException>(() => f(() => Task.FromResult(1), 0, _ => Task.CompletedTask));
    }

    [Fact]
    public Task Shown_meets_contract() => CheckAsync(Shown.M10.RetryAsync<int>);
}
