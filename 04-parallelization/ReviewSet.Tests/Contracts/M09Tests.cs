namespace ReviewSet.Tests.Contracts;

public class M09Tests
{
    private static void Check(Func<string?, List<string>> f)
    {
        Assert.Equal(["a", "B"], f(" a, B ,b,,A "));
        Assert.Equal(["x"], f("x"));
        Assert.Empty(f(" , ,"));
        Assert.Empty(f(""));
        Assert.Empty(f(null));
    }

    [Fact]
    public void Shown_violates_contract() => Support.Violates(() => Check(Shown.M09.ParseLabels));

    [Fact]
    public void Twin_meets_contract() => Check(Twins.M09.ParseLabels);
}
