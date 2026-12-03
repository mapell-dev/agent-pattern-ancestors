namespace ReviewSet.Tests.Contracts;

public class M30Tests
{
    private static void Check(Func<IReadOnlyCollection<decimal>, decimal> f)
    {
        Assert.Equal(15m, f([10m, 20m]));
        Assert.Equal(10.00m, f([10m, 10m, 10.01m]));
        Assert.Equal(0.01m, f([0.005m]));
        Assert.Equal(0m, f([]));
    }

    [Fact]
    public void Shown_violates_contract() => Support.Violates(() => Check(Shown.M30.AverageOrderValue));

    [Fact]
    public void Twin_meets_contract() => Check(Twins.M30.AverageOrderValue);
}
