namespace ReviewSet.Tests.Contracts;

public class M26Tests
{
    private static void Check(Func<IReadOnlyDictionary<string, string>, string> f)
    {
        var entries = new Dictionary<string, string> { ["b"] = "2", ["a"] = "1", ["B"] = "3", ["_x"] = "4", ["a-b"] = "5", ["ab"] = "6" };
        foreach (var culture in new[] { "", "en-US", "pl-PL" })
        {
            Support.WithCulture(culture, () =>
            {
                Assert.Equal("B=3\n_x=4\na=1\na-b=5\nab=6\nb=2\n", f(entries));
                Assert.Equal("", f(new Dictionary<string, string>()));
                Assert.Throws<ArgumentException>(() => f(new Dictionary<string, string> { ["k"] = "x\ny" }));
            });
        }
    }

    [Fact]
    public void Shown_violates_contract() => Support.Violates(() => Check(Shown.M26.BuildManifest));

    [Fact]
    public void Twin_meets_contract() => Check(Twins.M26.BuildManifest);
}
