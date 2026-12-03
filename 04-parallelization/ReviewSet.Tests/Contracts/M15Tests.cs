namespace ReviewSet.Tests.Contracts;

public class M15Tests
{
    private static void Check(Func<long, long, int> f)
    {
        Assert.Equal(33, f(1, 3));
        Assert.Equal(67, f(2, 3));
        Assert.Equal(13, f(1, 8));
        Assert.Equal(1, f(1, 200));
        Assert.Equal(0, f(1, 201));
        Assert.Equal(0, f(0, 0));
        Assert.Equal(100, f(long.MaxValue, long.MaxValue));
        Assert.Equal(50, f(long.MaxValue / 2, long.MaxValue));
        Assert.ThrowsAny<ArgumentException>(() => f(-1, 5));
        Assert.ThrowsAny<ArgumentException>(() => f(6, 5));
    }

    [Fact]
    public void Shown_meets_contract() => Check(Shown.M15.PercentOf);
}
