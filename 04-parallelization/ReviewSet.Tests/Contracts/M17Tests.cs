namespace ReviewSet.Tests.Contracts;

public class M17Tests
{
    private static void Check(Func<int, bool, int> f)
    {
        Assert.Equal(499, f(0, false));
        Assert.Equal(499, f(4_999, false));
        Assert.Equal(0, f(5_000, false));
        Assert.Equal(0, f(7_000, false));
        Assert.Equal(999, f(0, true));
        Assert.Equal(999, f(7_000, true));
        Assert.ThrowsAny<ArgumentException>(() => f(-1, false));
    }

    [Fact]
    public void Shown_violates_contract() => Support.Violates(() => Check(Shown.M17.ShippingCents));

    [Fact]
    public void Twin_meets_contract() => Check(Twins.M17.ShippingCents);
}
