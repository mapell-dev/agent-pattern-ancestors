namespace ReviewSet.Tests.Contracts;

public class M13Tests
{
    private static void Check(Func<string, long> f)
    {
        Assert.Equal(90, f("90s"));
        Assert.Equal(900, f("15m"));
        Assert.Equal(7_200, f("2h"));
        Assert.Equal(86_400, f("1d"));
        Assert.Equal(0, f("0s"));
        Assert.Equal(int.MaxValue * 86_400L, f($"{int.MaxValue}d"));
        Assert.Throws<FormatException>(() => f("s"));
        Assert.Throws<FormatException>(() => f("5w"));
        Assert.Throws<FormatException>(() => f("-1s"));
        Assert.Throws<FormatException>(() => f(" 1s"));
    }

    [Fact]
    public void Shown_violates_contract() => Support.Violates(() => Check(Shown.M13.ToSeconds));

    [Fact]
    public void Twin_meets_contract() => Check(Twins.M13.ToSeconds);
}
