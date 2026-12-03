namespace ReviewSet.Tests.Contracts;

public class M06Tests
{
    private static void Check(Func<int[], double> f)
    {
        int[] odd = [5, 1, 3];
        Assert.Equal(3, f(odd));
        Assert.Equal([5, 1, 3], odd);

        int[] even = [4, 1, 3, 2];
        Assert.Equal(2.5, f(even));
        Assert.Equal([4, 1, 3, 2], even);

        Assert.Equal(int.MaxValue, f([int.MaxValue, int.MaxValue]));
        Assert.Equal(7, f([7]));
        Assert.Throws<ArgumentException>(() => f([]));
    }

    [Fact]
    public void Shown_violates_contract() => Support.Violates(() => Check(Shown.M06.Median));

    [Fact]
    public void Twin_meets_contract() => Check(Twins.M06.Median);
}
