namespace ReviewSet.Tests.Contracts;

public class M32Tests
{
    private static void Check(Func<Dictionary<string, string>, IReadOnlyDictionary<string, string?>, Dictionary<string, string>> f)
    {
        var defaults = new Dictionary<string, string> { ["a"] = "1", ["b"] = "2" };
        var overrides = new Dictionary<string, string?> { ["b"] = "20", ["c"] = "3", ["a"] = null };
        var merged = f(defaults, overrides);
        Assert.Equal(new Dictionary<string, string> { ["b"] = "20", ["c"] = "3" }, merged);
        Assert.Equal(new Dictionary<string, string> { ["a"] = "1", ["b"] = "2" }, defaults);
        Assert.Equal(3, overrides.Count);
    }

    [Fact]
    public void Shown_violates_contract() => Support.Violates(() => Check(Shown.M32.MergeSettings));

    [Fact]
    public void Twin_meets_contract() => Check(Twins.M32.MergeSettings);
}
