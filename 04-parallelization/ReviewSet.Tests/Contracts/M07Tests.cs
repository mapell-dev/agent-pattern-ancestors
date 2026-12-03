namespace ReviewSet.Tests.Contracts;

public class M07Tests
{
    private static void Check(Func<string, int, string> f)
    {
        Assert.Equal("hello", f("hello", 5));
        Assert.Equal("hello", f("hello", 9));
        Assert.Equal("hell…", f("hello world", 5));
        Assert.Equal("…", f("ab", 1));
        Assert.Equal("a…", f("abc", 2));
        Assert.ThrowsAny<ArgumentException>(() => f("abc", 0));
    }

    [Fact]
    public void Shown_violates_contract() => Support.Violates(() => Check(Shown.M07.Truncate));

    [Fact]
    public void Twin_meets_contract() => Check(Twins.M07.Truncate);
}
