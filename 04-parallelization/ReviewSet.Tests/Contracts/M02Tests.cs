namespace ReviewSet.Tests.Contracts;

public class M02Tests
{
    private static void Check(Func<string, IEnumerable<string>> f)
    {
        var lines = f("a\n   \r\n b \r\nc\n");
        Assert.Equal(["a", "b", "c"], lines);
        Assert.Equal(["a", "b", "c"], lines);
        Assert.Empty(f(""));
    }

    [Fact]
    public void Shown_violates_contract() => Support.Violates(() => Check(Shown.M02.NonBlankLines));

    [Fact]
    public void Twin_meets_contract() => Check(Twins.M02.NonBlankLines);
}
