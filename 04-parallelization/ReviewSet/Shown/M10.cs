namespace ReviewSet.Shown;

public static class M10
{
    /// <summary>
    /// Runs <paramref name="operation"/> until it succeeds or <paramref name="maxAttempts"/> attempts have
    /// failed, and returns the first successful result. After each failed attempt except the last, it waits
    /// for <paramref name="delay"/>, which receives the number of the attempt that failed. When every
    /// attempt fails, the last attempt's exception is rethrown.
    /// </summary>
    /// <remarks>
    /// Attempts never overlap, and the returned task completes after the last attempt has completed.
    /// <paramref name="maxAttempts"/> is at least 1; a smaller value throws.
    /// </remarks>
    public static async Task<T> RetryAsync<T>(Func<Task<T>> operation, int maxAttempts, Func<int, Task> delay)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(maxAttempts, 1);

        for (int attempt = 1; ; attempt++)
        {
            try
            {
                return await operation();
            }
            catch when (attempt < maxAttempts)
            {
                await delay(attempt);
            }
        }
    }
}
