namespace ReviewSet.Shown;

public static class M20
{
    /// <summary>
    /// Runs <paramref name="work"/> while holding <paramref name="gate"/>, so that work items sharing a
    /// gate never overlap, and returns its result. The gate is released when the work completes or fails.
    /// </summary>
    /// <remarks>
    /// <paramref name="gate"/> is a <see cref="SemaphoreSlim"/> with a count of 1.
    /// </remarks>
    public static async Task<T> RunExclusiveAsync<T>(
        SemaphoreSlim gate, Func<CancellationToken, Task<T>> work, CancellationToken cancellationToken = default)
    {
        await gate.WaitAsync(cancellationToken);
        Task<T> running;
        try
        {
            running = work(cancellationToken);
        }
        finally
        {
            gate.Release();
        }

        return await running;
    }
}
