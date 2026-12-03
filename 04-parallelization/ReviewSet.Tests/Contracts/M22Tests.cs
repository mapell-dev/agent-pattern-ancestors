namespace ReviewSet.Tests.Contracts;

public class M22Tests
{
    private static void Check(Func<string, IEnumerable<string[]>> f)
    {
        var rows = f("a, b\n\n c ,d\r\ne\rf,");
        string[][] expected = [["a", "b"], ["c", "d"], ["e"], ["f", ""]];
        Assert.Equal(expected, rows);
        Assert.Equal(expected, rows);
        Assert.Empty(f(""));
        Assert.Empty(f(" \n  "));
    }

    [Fact]
    public void Shown_meets_contract() => Check(Shown.M22.ReadRows);
}
