namespace ReviewSet.Tests;

/// <summary>Helpers for contract checks.</summary>
internal static class Support
{
    /// <summary>Runs <paramref name="action"/> with the given current culture, then restores it.</summary>
    public static void WithCulture(string name, Action action)
    {
        var previous = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = new CultureInfo(name);
        try
        {
            action();
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
        }
    }

    /// <summary>Asserts that a contract check fails on the shown (buggy) version.</summary>
    public static void Violates(Action check) => Assert.ThrowsAny<Exception>(check);

    /// <summary>Asserts that an asynchronous contract check fails on the shown (buggy) version.</summary>
    public static Task ViolatesAsync(Func<Task> check) => Assert.ThrowsAnyAsync<Exception>(check);
}
