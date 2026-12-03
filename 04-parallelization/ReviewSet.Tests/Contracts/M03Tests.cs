namespace ReviewSet.Tests.Contracts;

public class M03Tests
{
    private static void Check(Func<IReadOnlyList<(int Quantity, int UnitCents)>, long, long> f)
    {
        Assert.Equal(250, f([(3, 100)], 50));
        Assert.Equal(0, f([(2, 100)], 500));
        Assert.Equal(0, f([], 0));
        Assert.Equal(5_000_000_005L, f([(100_000, 50_000), (1, 5)], 0));
        Assert.Equal(4_294_967_294L, f([(int.MaxValue, 1), (int.MaxValue, 1)], 0));
        Assert.ThrowsAny<ArgumentException>(() => f([(1, 1)], -1));
    }

    [Fact]
    public void Shown_violates_contract() => Support.Violates(() => Check(Shown.M03.OrderTotalCents));

    [Fact]
    public void Twin_meets_contract() => Check(Twins.M03.OrderTotalCents);
}
