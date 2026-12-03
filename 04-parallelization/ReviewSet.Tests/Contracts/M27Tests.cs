namespace ReviewSet.Tests.Contracts;

public class M27Tests
{
    private static void Check(Func<IReadOnlyList<double>, int, double[]> f)
    {
        double[] values = [1, 2, 3, 4];
        Assert.Equal([1.5, 2.5, 3.5], f(values, 2));
        Assert.Equal([2.5], f(values, 4));
        Assert.Equal([1, 2, 3, 4], f(values, 1));
        Assert.Empty(f(values, 5));
        Assert.Empty(f([], 1));
        Assert.ThrowsAny<ArgumentException>(() => f(values, 0));
    }

    [Fact]
    public void Shown_violates_contract() => Support.Violates(() => Check(Shown.M27.MovingAverage));

    [Fact]
    public void Twin_meets_contract() => Check(Twins.M27.MovingAverage);
}
