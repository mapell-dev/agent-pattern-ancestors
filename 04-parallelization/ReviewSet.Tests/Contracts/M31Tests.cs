namespace ReviewSet.Tests.Contracts;

public class M31Tests
{
    private static void Check(Func<int[], int[]> f)
    {
        int[] ids = [3, 1, 3, 2, 1];
        Assert.Equal([3, 1, 2], f(ids));
        Assert.Equal([3, 1, 3, 2, 1], ids);
        Assert.Empty(f([]));
    }

    [Fact]
    public void Shown_meets_contract() => Check(Shown.M31.RemoveDuplicates);
}
