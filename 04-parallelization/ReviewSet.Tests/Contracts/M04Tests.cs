namespace ReviewSet.Tests.Contracts;

public class M04Tests
{
    private static void Check(Func<IReadOnlyList<int>, int, int, List<int>> f)
    {
        int[] items = [1, 2, 3, 4, 5];
        Assert.Equal([1, 2], f(items, 1, 2));
        Assert.Equal([3, 4], f(items, 2, 2));
        Assert.Equal([5], f(items, 3, 2));
        Assert.Empty(f(items, 4, 2));
        Assert.Equal(items, f(items, 1, 10));
        Assert.Equal(items, f(items, 1, 5));
        Assert.Empty(f([], 1, 3));
        Assert.Empty(f(items, int.MaxValue, int.MaxValue));
        Assert.Equal(items, f(items, 1, int.MaxValue));
        Assert.ThrowsAny<ArgumentException>(() => f(items, 0, 2));
        Assert.ThrowsAny<ArgumentException>(() => f(items, 1, 0));
    }

    [Fact]
    public void Shown_violates_contract() => Support.Violates(() => Check(Shown.M04.GetPage<int>));

    [Fact]
    public void Twin_meets_contract() => Check(Twins.M04.GetPage<int>);
}
