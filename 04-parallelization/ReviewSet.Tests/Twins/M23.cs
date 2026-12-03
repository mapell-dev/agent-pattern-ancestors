namespace ReviewSet.Twins;

public static class M23
{
    /// <summary>
    /// Decides whether a failed HTTP request should be retried. A request is retried on 408 Request
    /// Timeout, 429 Too Many Requests, 500, 502, 503 and 504, as long as <paramref name="attempt"/> is
    /// below <paramref name="maxAttempts"/>. No other status code is retried. A
    /// <paramref name="maxAttempts"/> below 1 throws.
    /// </summary>
    public static bool ShouldRetry(int statusCode, int attempt, int maxAttempts)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(maxAttempts, 1);

        if (attempt >= maxAttempts)
        {
            return false;
        }

        switch (statusCode)
        {
            case 408:
            case 429:
            case 500:
            case 502:
            case 503:
            case 504:
                return true;
            default:
                return false;
        }
    }
}
