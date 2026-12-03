namespace ReviewSet.Tests.Contracts;

public class M20Tests
{
    private static async Task CheckAsync(Func<SemaphoreSlim, Func<CancellationToken, Task<int>>, CancellationToken, Task<int>> f)
    {
        using var gate = new SemaphoreSlim(1, 1);
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        int running = 0;
        int maxRunning = 0;
        async Task<int> Work(CancellationToken cancellationToken)
        {
            int now = Interlocked.Increment(ref running);
            maxRunning = Math.Max(maxRunning, now);
            await release.Task;
            Interlocked.Decrement(ref running);
            return now;
        }

        var first = f(gate, Work, default);
        var second = f(gate, Work, default);
        Assert.Equal(1, maxRunning);
        release.SetResult();
        int[] results = await Task.WhenAll(first, second);
        Assert.Equal([1, 1], results);
        Assert.Equal(1, gate.CurrentCount);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => f(gate, _ => Task.FromException<int>(new InvalidOperationException()), default));
        Assert.Equal(1, gate.CurrentCount);
    }

    [Fact]
    public Task Shown_violates_contract() => Support.ViolatesAsync(() => CheckAsync(Shown.M20.RunExclusiveAsync));

    [Fact]
    public Task Twin_meets_contract() => CheckAsync(Twins.M20.RunExclusiveAsync);
}
