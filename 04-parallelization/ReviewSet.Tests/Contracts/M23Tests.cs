namespace ReviewSet.Tests.Contracts;

public class M23Tests
{
    private static void Check(Func<int, int, int, bool> f)
    {
        foreach (int code in new[] { 408, 429, 500, 502, 503, 504 })
        {
            Assert.True(f(code, 1, 3));
            Assert.False(f(code, 3, 3));
        }

        foreach (int code in new[] { 200, 400, 401, 404, 501, 505 })
        {
            Assert.False(f(code, 1, 3));
        }

        Assert.ThrowsAny<ArgumentException>(() => f(503, 0, 0));
    }

    [Fact]
    public void Shown_violates_contract() => Support.Violates(() => Check(Shown.M23.ShouldRetry));

    [Fact]
    public void Twin_meets_contract() => Check(Twins.M23.ShouldRetry);
}
